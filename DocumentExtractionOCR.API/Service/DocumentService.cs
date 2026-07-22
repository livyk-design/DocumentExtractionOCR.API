using DocumentExtractionOCR.API.Domain.Models.JSON;
using DocumentExtractionOCR.API.Service.TesseractProcesses;
using System.IO;
using DocumentExtractionOCR.API.Domain.Models;
using DocumentExtractionOCR.API.Interfaces;

namespace DocumentExtractionOCR.API.Service
{
    public class DocumentService(
        IOcrProcessor documentProcessor,
        DataExtractionService dataExtractionService,
        IFileStorageService fileStorageService,
        ICsvService csvService)
    {
        private readonly IOcrProcessor _documentProcessor = documentProcessor;
        private readonly DataExtractionService _dataExtractionService = dataExtractionService;
        private readonly IFileStorageService _fileStorageService = fileStorageService;
        private readonly ICsvService _csvService = csvService;
        public async Task<List<ExtractionResult>> ProcessFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException("No file provided");
            }
            //Convert uploaded file into a temporary/local file
            string tempPath = await _fileStorageService.SaveTemporaryFile(file);

            try
            {
                var results = ProcessFile(tempPath, Path.GetFileName(file.FileName));

                await ProcessAndCreateCsv(results);

                return results;
            }
            finally
            {
                _fileStorageService.DeleteFile(tempPath);
            }
        }
        public List<ExtractionResult> ProcessFile(string filePath, string origFileName = "")
        {
            origFileName = string.IsNullOrEmpty(origFileName)
                ? filePath
                : origFileName;

            var ocrText = string.Empty;

            Console.WriteLine($"{DateTime.Now} : [INFO] : Gettting ready to scan image : {origFileName}");
            
            try
            {
                ocrText = _documentProcessor.Process(filePath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{DateTime.Now} : [ERROR] : OCR failed for {origFileName}: {ex.Message}");

                CsvFailedFiles.Create(origFileName);

                return new List<ExtractionResult>();
            }

            Console.WriteLine($"{DateTime.Now} : [INFO] : Getting ready to extract from text");
            return _dataExtractionService.Extract(origFileName, ocrText);
        }
        public async Task<List<ExtractionResult>> ProcessDirectory(string directoryPath)
        {
            var results = new List<ExtractionResult>();

            foreach (var filePath in Directory.GetFiles(directoryPath))
            {
                try
                {
                    results.AddRange(ProcessFile(filePath));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"{DateTime.Now} : [ALERT] : Failed to processs '{filePath}' : {ex.Message}");
                    //continue with next file
                }
            }

            await ProcessAndCreateCsv(results);

            return results;
        }
        private async Task<List<ExtractionResult>> ProcessAndCreateCsv(List<ExtractionResult> results)
        {
            if (results.Count == 0)
            {
                Console.WriteLine($"{DateTime.Now} : [ALERT] : No results from extraction");
            }
            else
            {
                Console.WriteLine($"{DateTime.Now} : [INFO] : Results count: {results.Count}");
                await _csvService.CreateCsvFiles(results);
            }
            return results;
        }
    }
}
