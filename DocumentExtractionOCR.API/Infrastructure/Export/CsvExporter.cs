using DocumentExtractionOCR.API.Domain.Models;
using DocumentExtractionOCR.API.Interfaces;
using OpenCvSharp;

namespace DocumentExtractionOCR.API.Infrastructure.Export
{
    public class CsvExporter (
        ExportFileManager exportFileManager,
        ILogger<CsvExporter> logger) : IDataExporter
    {
        private readonly ExportFileManager _exportFileManager = exportFileManager;
        private readonly ILogger<CsvExporter> _logger = logger;

        public async Task<string> Create(ExportData exportData, string outputPath)
        {
            List<string> allHeaders = exportData.Headers;

            List<List<string>> results = exportData.Rows;

            bool writeHeader = false;

            outputPath = await _exportFileManager.BuildPath(outputPath);

            // Check if the file exists and if it has the same headers
            if (!File.Exists(outputPath) || new FileInfo(outputPath).Length == 0)
            {
                writeHeader = true;
            }
            else
            {
                string[] headerLine = File.ReadLines(outputPath)
                    .First()
                    .Split(',');

                bool sameHeader = headerLine
                    .Select(x => x.Trim())
                    .SequenceEqual(allHeaders.Select(x => x.Trim()));

                // If the headers are not the same, create a new file with a timestamp
                if (!sameHeader)
                {
                    outputPath = await _exportFileManager.BuildPath(outputPath);

                    writeHeader = true;
                }
            }

            using var writer = new StreamWriter(outputPath, append: !writeHeader);

            if (writeHeader)
            {
                _logger.LogInformation(
                    "Appending headers to the file : {OutputPath}",
                    outputPath);

                await writer.WriteLineAsync(string.Join(",", allHeaders));
            }

            await writer.WriteLineAsync(string.Join(Environment.NewLine, 
                results.Select(x => string.Join(",", x))));

            return outputPath;
        }
    }
}
