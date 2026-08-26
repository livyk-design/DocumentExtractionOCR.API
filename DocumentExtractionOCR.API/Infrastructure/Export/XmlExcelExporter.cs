using ClosedXML.Excel;
using DocumentExtractionOCR.API.Domain.Models;
using DocumentExtractionOCR.API.Enums;
using DocumentExtractionOCR.API.Interfaces;

namespace DocumentExtractionOCR.API.Infrastructure.Export
{
    public class XmlExcelExporter(
       ExportFileManager exportFileManager,
       ILogger<XmlExcelExporter> logger) : IDataExporter
    {
        private readonly ExportFileManager _exportFileManager = exportFileManager;
        private readonly ILogger<XmlExcelExporter> _logger = logger;

        public async Task<string> Create(
            ExportData exportData,
            string outputPath)
        {
            outputPath =
                await _exportFileManager.BuildPath(outputPath);

            XLWorkbook workbook;
            IXLWorksheet worksheet;

            bool fileExists = File.Exists(outputPath);

            if (fileExists)
            {
                workbook = new XLWorkbook(outputPath);
                worksheet = workbook.Worksheet(1);

                ExcelHeaderCheckStatus status =
                    CheckHeaders(
                        worksheet,
                        exportData.Headers);

                if (status == ExcelHeaderCheckStatus.Mismatch)
                {
                    workbook.Dispose();

                    outputPath =
                        await _exportFileManager.BuildPath(outputPath);

                    workbook = new XLWorkbook();
                    worksheet =
                        workbook.AddWorksheet("Results");

                    WriteHeaders(
                        worksheet,
                        exportData.Headers);
                }
                else if (status == ExcelHeaderCheckStatus.Missing)
                {
                    WriteHeaders(
                        worksheet,
                        exportData.Headers);
                }
            }
            else
            {
                workbook = new XLWorkbook();

                worksheet =
                    workbook.AddWorksheet("Results");

                WriteHeaders(
                    worksheet,
                    exportData.Headers);
            }

            ValidateRows(
                exportData.Rows,
                exportData.Headers.Count);

            int nextRow =
                worksheet.LastRowUsed()?.RowNumber() + 1
                ?? 2;

            foreach (List<string> row in exportData.Rows)
            {
                for (int c = 0;
                     c < exportData.Headers.Count;
                     c++)
                {
                    worksheet
                        .Cell(nextRow, c + 1)
                        .Value = row[c];
                }

                nextRow++;
            }

            workbook.SaveAs(outputPath);
            workbook.Dispose();

            _logger.LogInformation(
                "Exported {RowCount} rows to {OutputPath}",
                exportData.Rows.Count,
                outputPath);

            return outputPath;
        }

        private ExcelHeaderCheckStatus CheckHeaders(
            IXLWorksheet worksheet,
            IReadOnlyList<string> expectedHeaders)
        {
            bool firstRowEmpty = expectedHeaders
                .Select(
                    (_, index) =>
                        worksheet.Cell(1, index + 1).GetString())
                .All(string.IsNullOrWhiteSpace);

            if (firstRowEmpty)
            {
                return ExcelHeaderCheckStatus.Missing;
            }

            for (int c = 0;
                 c < expectedHeaders.Count;
                 c++)
            {
                string existing =
                    worksheet
                        .Cell(1, c + 1)
                        .GetString()
                        .Trim();

                string expected =
                    expectedHeaders[c].Trim();

                if (!string.Equals(
                    existing,
                    expected,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return ExcelHeaderCheckStatus.Mismatch;
                }
            }

            return ExcelHeaderCheckStatus.Match;
        }

        private static void WriteHeaders(
            IXLWorksheet worksheet,
            IReadOnlyList<string> headers)
        {
            for (int c = 0;
                 c < headers.Count;
                 c++)
            {
                worksheet
                    .Cell(1, c + 1)
                    .Value = headers[c];
            }
        }

        private static void ValidateRows(
            IReadOnlyList<List<string>> rows,
            int expectedColumnCount)
        {
            for (int r = 0;
                 r < rows.Count;
                 r++)
            {
                if (rows[r].Count != expectedColumnCount)
                {
                    throw new InvalidOperationException(
                        $"Row {r + 1} has {rows[r].Count} values, " +
                        $"but {expectedColumnCount} were expected.");
                }
            }
        }
    }
}