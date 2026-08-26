using DocumentExtractionOCR.API.Application.Validation;
using DocumentExtractionOCR.API.Domain.Models;
using DocumentExtractionOCR.API.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Office.Interop.Excel;
using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Threading.Tasks;

namespace DocumentExtractionOCR.API.Service
{
    public class DocumentService(
        IOcrProcessor documentProcessor,
        DataExtractionService dataExtractionService,
        IFileStorageService fileStorageService,
        DataExportService dataExportService,
        FileUploadValidator validator,
        ISystemResourceMonitor resourceMonitor,
        IPdfTextExtractor pdfTextExtractor,
        ILogger<DocumentService> logger)
    {
        private readonly IOcrProcessor _documentProcessor = documentProcessor;
        private readonly DataExtractionService _dataExtractionService = dataExtractionService;
        private readonly IFileStorageService _fileStorageService = fileStorageService;
        private readonly DataExportService _dataExportService = dataExportService;
        private readonly FileUploadValidator _validator = validator;
        private readonly ISystemResourceMonitor _resourceMonitor = resourceMonitor;
        private readonly IPdfTextExtractor _pdfTextExtractor = pdfTextExtractor;
        private readonly ILogger<DocumentService> _logger = logger;

        public async Task<List<ExtractionResult>> ProcessUploadedFileAsync(
            IFormFile file,
            CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(file);

            if (file.Length == 0)
            {
                throw new ArgumentException(
                    "The uploaded file is empty.",
                    nameof(file));
            }

            //Convert uploaded file into a temporary/local file
            string tempPath = await _fileStorageService.SaveTemporaryFileAsync(file);

            try
            {
                List<ExtractionResult> results = await ProcessFileAsync(
                    tempPath,
                    Path.GetFileName(file.FileName),
                    ct : ct) ?? [];

                await ProcessExportAsync(results);

                return results;
            }
            finally
            {
                _fileStorageService.DeleteFile(tempPath);
            }
        }
        public async Task<List<ExtractionResult>?> ProcessFileAsync(
            string filePath,
            string displayFileName,
            CancellationToken ct = default)
        {
            bool isValid = await _validator.Validate(filePath);

            if (!isValid)
            {
                _logger.LogError(
                    "File has an invalid type or size : {FileName}",
                    displayFileName);

                return [];
            }

            _logger.LogInformation(
                "Gettting ready to scan image : {FileName}",
                displayFileName);

            string text = string.Empty;

            //Some PDFs are text-based. Therefore we can extract text from them which would save us the time of having to use Tesseract OCR
            if (Path.GetExtension(filePath).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                bool isExtractedText = _pdfTextExtractor.TryExtractText(filePath, out string pdfText);

                if (isExtractedText)
                {
                    text = pdfText;
                }
            }
            else
            {
                try
                {
                    // If it is not a PDF, we will then use Tesseract OCR
                    text = string.IsNullOrEmpty(text)
                        ? _documentProcessor.Process(filePath)
                        : text;
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "OCR Extraction failed for {FileName}",
                        displayFileName);
                }
            }

            if (string.IsNullOrEmpty(text))
            {
                CsvFailedFiles.Create(displayFileName);

                return [];
            }

            _logger.LogInformation(
                "Getting ready to extract from text to build our results : {FileName}",
                displayFileName);

            return _dataExtractionService.Extract(displayFileName, text);
        }
        public async Task<List<ExtractionResult>> ProcessDirectory(
            string directoryPath,
            CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(directoryPath))
            {
                throw new ArgumentException(
                    "A directory path is required",
                    nameof(directoryPath));
            }

            if (!Directory.Exists(directoryPath))
            {
                throw new DirectoryNotFoundException(
                    $"The directory does not exist: {directoryPath}");
            }

            string[] files = Directory.GetFiles(directoryPath);

            if (files.Length == 0)
            {
                throw new ArgumentException(
                    "Directory must contain files",
                    nameof(directoryPath));
            }

            List<ExtractionResult> results = [];

            const int batchSize = 4;

            foreach (string[] batch in files.Chunk(batchSize))
            {
                ct.ThrowIfCancellationRequested();

                int parallelism = _resourceMonitor.GetRecommendedParallelism();

                _logger.LogInformation(
                    "Processing next batch with concurrency {Parallism}",
                    parallelism);

                ParallelOptions options = new()
                {
                    CancellationToken = ct,

                    // Reminder: OCR scans can be expensive
                    MaxDegreeOfParallelism = 3
                };

                ConcurrentBag<ExtractionResult> batchResults = [];

                await Parallel.ForEachAsync(
                    files,
                    options,
                    async (filePath, ct) =>
                {
                    string? tempPath = null;

                    try
                    {
                        tempPath = await _fileStorageService.CopyTemporaryFileAsync(filePath, ct);

                        List<ExtractionResult> fileResults = await ProcessFileAsync(
                            tempPath,
                            Path.GetFileName(filePath),
                            ct: ct) ?? [];

                        foreach (ExtractionResult result in fileResults)
                        {
                            batchResults.Add(result);
                        }
                    }
                    catch (OperationCanceledException)
                        when (ct.IsCancellationRequested)
                    {
                        throw;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(
                            ex,
                            "Failed to process {FilePath}",
                            filePath);

                        //continue with next file
                    }
                    finally
                    {
                        if (tempPath is not null)
                            _fileStorageService.DeleteFile(tempPath);
                    }
                });

                results.AddRange(batchResults);
            }

            await ProcessExportAsync(results);

            return results;
        }
        private async Task<List<ExtractionResult>> ProcessExportAsync(List<ExtractionResult> results)
        {
            if (results.Count == 0)
            {
                _logger.LogWarning("No results from extraction");
            }
            else
            {
                _logger.LogInformation(
                    "Results count: {ResultsCount}",
                    results.Count);

                await _dataExportService.ExportAsync(results);
            }
            return results;
        }
    }
}
