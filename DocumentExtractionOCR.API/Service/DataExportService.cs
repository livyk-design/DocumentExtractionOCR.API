using DocumentExtractionOCR.API.Domain.Models;
using DocumentExtractionOCR.API.Infrastructure.Export;
using DocumentExtractionOCR.API.Interfaces;
using UglyToad.PdfPig.DocumentLayoutAnalysis.Export;

namespace DocumentExtractionOCR.API.Service
{
    public class DataExportService(
        IEnumerable<IDataExporter> exporters,
        ILogger<DataExportService> logger)
    {
        private readonly IReadOnlyCollection<IDataExporter> _exporters = [.. exporters];

        private readonly ILogger<DataExportService> _logger = logger;

        public IDataExporter GetExporter(string exportType)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(exportType);

            return exportType.ToLowerInvariant() switch
            {
                "csv" => GetRequiredExporter<CsvExporter>(),

                "excel" or "xls" or "xlsx" =>
                         GetRequiredExporter<XmlExcelExporter>(),

                _ => throw new NotSupportedException(
                    $"Export type '{exportType}' is not supported")
            };
        }

        private TExporter GetRequiredExporter<TExporter>()
            where TExporter : IDataExporter
        {
            return _exporters
                .OfType<TExporter>()
                .FirstOrDefault()
                ?? throw new InvalidOperationException(
                    $"Exporter '{typeof(TExporter).Name}' is not registered");
        }

        public async Task ExportAsync(
            IEnumerable<ExtractionResult> results)
        {
            var groupedFiles = results.GroupBy(x => x.ExportFilePath);

            foreach (var group in groupedFiles)
            {
                DateTime currentDate = DateTime.Now;

                FileInfo g = new FileInfo(group.Key);

                string userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

                string path = Path.Combine(userProfile,

                    $"{Path.GetFileNameWithoutExtension(group.Key)}_{currentDate:yyyyMMdd}");


                List<string> keyNames = [.. group
                    .SelectMany(x => x.ContentFound.Keys)
                    .Distinct()];

                List<string> allHeaderNames =
                [
                    "ImagePath",
                    "Type"
                ];

                allHeaderNames = [.. allHeaderNames, .. keyNames];

                List<List<string>> rows = [];

                foreach (ExtractionResult result in group)
                {
                    string imagePath = result.ImagePath;
                    string type = result.Type;
                    List<string> contentValues =
                    [
                        imagePath,
                        type
                    ];

                    foreach (string keyName in keyNames)
                    {
                        string contentValue = result.ContentFound.ContainsKey(keyName)
                            ? result.ContentFound[keyName]
                            : string.Empty;

                        contentValues.Add(contentValue);
                    }

                    rows.Add(contentValues);
                }

                ExportData exportData = new()
                {
                    Headers = allHeaderNames,
                    Rows = rows
                };

                List<string> outputPaths = [.. await Task.WhenAll(
                    GetExporter("csv")
                    .Create(exportData, $"{path}.csv"),

                    GetExporter("excel")
                    .Create(exportData, $"{path}.xlsx")
                )];

                foreach (string outputPath in outputPaths)
                {
                    if (!File.Exists(outputPath))
                    {
                        _logger.LogError(
                            "File does not exists: {OutputPath}",
                            outputPath);

                        throw new ArgumentException(
                            "The expected export file was not created.",
                            outputPath);
                    }
                }
            }
        }
    }
}