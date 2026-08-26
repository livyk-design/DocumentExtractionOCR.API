//using DocumentExtractionOCR.API.Domain.Models;
//using DocumentExtractionOCR.API.Enums;
//using DocumentExtractionOCR.API.Interfaces;
//using System;
//using System.Diagnostics;
//using System.Linq.Expressions;
//using System.Runtime.InteropServices;
//using System.Threading.Tasks;
//using Excel = Microsoft.Office.Interop.Excel;

//namespace DocumentExtractionOCR.API.Infrastructure.Export
//{
//    /// <summary>
//    /// Exports prepared data to an Excel workbook, validates headers,
//    /// appends rows to the next available row, saves the workbook,
//    /// and releases Excel COM objects.
//    /// </summary>
//    public class ExcelExporter(
//        ExportFileManager exportFileManager,
//        ILogger<ExcelExporter> logger) : IDataExporter
//    {
//        private readonly ExportFileManager _exportFileManager = exportFileManager;
//        private readonly ILogger<ExcelExporter> _logger = logger;

//        public async Task<string> Create(ExportData exportData, string outputPath)
//        {
//            //Process[] processes = Process.GetProcessesByName("EXCEL");

//            //foreach (Process process in processes)
//            //{
//            //    try
//            //    {
//            //        process.Kill();
//            //    }
//            //    catch (Exception ex)
//            //    {
//            //        _logger.LogError(
//            //            "Could not kill the Excel process due to {Error}",
//            //            ex.Message);
//            //    }
//            //}

//            List<string> headers = exportData.Headers;
//            List<List<string>> rows = exportData.Rows;

//            outputPath = await _exportFileManager.BuildPath(outputPath);

//            Excel.Application? application = null;
//            Excel.Workbook? workbook = null;
//            Excel.Worksheet? worksheet = null;
//            Excel.Range? range = null;

//            bool isNewWorkBook = false;

//            try
//            {
//                application = new Excel.Application()
//                {
//                    Visible = false,
//                    DisplayAlerts = false
//                };

//                while (true)
//                {
//                    isNewWorkBook = !File.Exists(outputPath);

//                    if (isNewWorkBook)
//                    {
//                        workbook = application.Workbooks.Add();
//                    }
//                    else
//                    {
//                        workbook = application.Workbooks.Open(outputPath);

//                        ExcelHeaderCheckStatus status =
//                            CheckHeaders(worksheet, headers);

//                        if (status != ExcelHeaderCheckStatus.Mismatch)
//                        {
//                            if (status == ExcelHeaderCheckStatus.Missing)
//                            {
//                                WriteHeaders(worksheet, headers);
//                            }

//                            break;
//                        }

//                        _logger.LogWarning(
//                            "Headers mismatched for {OutputPath}. Generating new file",
//                            outputPath);

//                        ReleaseWorksheet(ref worksheet);

//                        workbook.Close(SaveChanges: false);

//                        ReleaseWorkbook(ref workbook);

//                        outputPath = await _exportFileManager.BuildPath(outputPath);

//                        _logger.LogInformation(
//                            "Generating new filename: {Filename}",
//                            outputPath);
//                    }

//                    if (rows.Count == 0)
//                    {
//                        _logger.LogWarning(
//                            "No rows to export to {Filename}",
//                            outputPath);

//                        SaveWorkbook(workbook, outputPath, isNewWorkBook);

//                        return outputPath;
//                    }

//                    ValidateRows(rows, headers.Count);

//                    object[,] data = BuildDataArray(rows, headers.Count);

//                    int nextEmptyRow = FindEmptyRow(worksheet);

//                    range = worksheet
//                        .Range[nextEmptyRow, 1]
//                        .Resize[rows.Count,
//                                headers.Count];

//                    range.Value2 = data;

//                    SaveWorkbook(workbook, outputPath, isNewWorkBook);

//                    _logger.LogInformation(
//                        "Successfully exported {RowCount} rows to {Filename}",
//                        rows.Count,
//                        outputPath);

//                    return outputPath;
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(
//                    ex,
//                    "Could not export data to Excel file : {Filename}",
//                    outputPath);

//                throw;
//            }
//            finally
//            {
//                if (range is not null)
//                {
//                    Marshal.ReleaseComObject(range);
//                    range = null;
//                }

//                ReleaseWorksheet(ref worksheet);

//                if (workbook is not null)
//                {
//                    workbook.Close(SaveChanges: false);

//                    ReleaseWorkbook(ref workbook);
//                }

//                if (application is not null)
//                {
//                    application.Quit();

//                    Marshal.ReleaseComObject(application);

//                    application = null;
//                }

//                GC.Collect();
//                GC.WaitForPendingFinalizers();
//            }

//            return outputPath ?? string.Empty;
//        }
//        private void WriteHeaders(
//            Excel.Worksheet worksheet,
//            IReadOnlyList<string> headers)
//        {
//            _logger.LogInformation(
//                "Writing {HeaderCount} headers",
//                headers.Count);

//            for (int c = 0; c < headers.Count; c++)
//            {
//                Excel.Range? cell = null;

//                try
//                {
//                    cell =
//                        (Excel.Range)worksheet.Cells[
//                            1,
//                            c + 1];

//                    cell.Value2 = headers[c];
//                }
//                finally
//                {
//                    if (cell is not null)
//                    {
//                        Marshal.ReleaseComObject(cell);
//                    }
//                }
//            }
//        }

//        private static object[,] BuildDataArray(
//            IReadOnlyList<List<string>> rows,
//            int columnCount)
//        {
//            object[,] data =
//                new object[
//                    rows.Count,
//                    columnCount];

//            for (int r = 0; r < rows.Count; r++)
//            {
//                for (int c = 0; c < columnCount; c++)
//                {
//                    data[r, c] =
//                        rows[r][c];
//                }
//            }

//            return data;
//        }

//        private static void ValidateRows(
//            IReadOnlyList<List<string>> rows,
//            int expectedColumnCount)
//        {
//            for (int r = 0; r < rows.Count; r++)
//            {
//                if (rows[r].Count != expectedColumnCount)
//                {
//                    throw new InvalidOperationException(
//                        $"Row {r + 1} contains " +
//                        $"{rows[r].Count} columns but " +
//                        $"{expectedColumnCount} were expected.");
//                }
//            }
//        }
                       
//        private ExcelHeaderCheckStatus CheckHeaders(
//            Excel.Worksheet worksheet,
//            IReadOnlyList<string> headerValues)
//        {
//            //Check if the first row is empty in the spreadsheet
//            bool firstRowisEmpty = headerValues
//                 .Select((_, index) =>
//                    ((Excel.Range)worksheet.Cells[1, index + 1]).Value2)
//                 .All(value => value is null);

//            if (firstRowisEmpty)
//            {
//                _logger.LogInformation("The first row of the Excel sheet is empty");

//                return ExcelHeaderCheckStatus.Missing;
//            }

//            // Compare the existing headers in the spreadsheet with the expected headers
//            for (int c = 1; c <= headerValues.Count; c++)
//            {
//                string existingHeader = Convert.ToString(
//                    ((Excel.Range)worksheet.Cells[1, c]).Value2)?.Trim()
//                    ?? string.Empty;

//                string expectedHeader = headerValues[c - 1].Trim();

//                if (!string.Equals(
//                    existingHeader,
//                    expectedHeader,
//                    StringComparison.OrdinalIgnoreCase))
//                {
//                    _logger.LogWarning("Headers mismatched");

//                    return ExcelHeaderCheckStatus.Mismatch;
//                }
//            }
           
//            _logger.LogInformation("Headers matched");

//            return ExcelHeaderCheckStatus.Match;
//        }

//        private int FindEmptyRow(
//           Excel.Worksheet worksheet)
//        {
//            Excel.Range? cells = null;
//            Excel.Range? firstCell = null;
//            Excel.Range? lastCell = null;

//            try
//            {
//                cells = worksheet.Cells;

//                firstCell =
//                    (Excel.Range)cells[1, 1];

//                lastCell = cells.Find(
//                    What: "*",
//                    After: firstCell,
//                    LookAt: Excel.XlLookAt.xlPart,
//                    LookIn: Excel.XlFindLookIn.xlFormulas,
//                    SearchOrder: Excel.XlSearchOrder.xlByRows,
//                    SearchDirection: Excel.XlSearchDirection.xlPrevious);

//                int nextEmptyRow =
//                    lastCell is null
//                        ? 2
//                        : lastCell.Row + 1;

//                _logger.LogInformation(
//                    "Returning next empty row : Row #{NextEmptyRow}",
//                    nextEmptyRow);

//                return nextEmptyRow;
//            }
//            finally
//            {
//                if (lastCell is not null)
//                {
//                    Marshal.ReleaseComObject(lastCell);
//                }

//                if (firstCell is not null)
//                {
//                    Marshal.ReleaseComObject(firstCell);
//                }

//                if (cells is not null)
//                {
//                    Marshal.ReleaseComObject(cells);
//                }
//            }
//        }

//        private static void SaveWorkbook(
//            Excel.Workbook workbook,
//            string outputPath,
//            bool isNewWorkbook)
//        {
//            if (isNewWorkbook)
//            {
//                workbook.SaveAs(outputPath);
//            }
//            else
//            {
//                workbook.Save();
//            }
//        }

//        private static void ReleaseWorksheet(
//            ref Excel.Worksheet? worksheet)
//        {
//            if (worksheet is null)
//            {
//                return;
//            }

//            Marshal.ReleaseComObject(worksheet);
//            worksheet = null;
//        }

//        private static void ReleaseWorkbook(
//            ref Excel.Workbook? workbook)
//        {
//            if (workbook is null)
//            {
//                return;
//            }

//            Marshal.ReleaseComObject(workbook);
//            workbook = null;
//        }
//    }
//}
