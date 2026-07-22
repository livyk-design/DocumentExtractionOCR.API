using DocumentExtractionOCR.API.Domain.Models;
using DocumentExtractionOCR.API.Interfaces;
using OpenCvSharp;

namespace DocumentExtractionOCR.API.Service
{
    public class CsvService : ICsvService
    {
        public async Task CreateCsvFiles(List<ExtractionResult> results)
        {
            var groupedCsvFiles = results.GroupBy(x => x.CSVPath);
            foreach (var group in groupedCsvFiles)
            {
                DateTime currentDate = DateTime.Now;

                FileInfo g = new FileInfo(group.Key);

                string userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

                string csvPath = Path.Combine(userProfile,

                    $"{Path.GetFileNameWithoutExtension(group.Key)}_{currentDate:yyyyMMdd}{g.Extension}");

                if (File.Exists(csvPath))
                {
                    Console.WriteLine($"{DateTime.Now} : [INFO] : Using pre-existing path : '{csvPath}'");
                }
                else
                { 
                    Console.WriteLine($"{DateTime.Now} : [INFO] : Creating csv path : '{csvPath}'");
                }

                await CreateCsv(csvPath, group.ToList());
            }
        }
        public static async Task CreateCsv(string csvPath, List<ExtractionResult> results)
        {
            List<string> headerNames = new() { "Image Path", "Type" };

            List<string> keyNames = results
                    .SelectMany(x => x.ContentFound.Keys)
                    .Distinct()
                    .ToList();

            List<string> allHeaders = [.. headerNames, .. keyNames];

            bool writeHeader = false;

            if (!File.Exists(csvPath) || new FileInfo(csvPath).Length == 0)
            {
                writeHeader = true;
            }
            else
            {
                string[] headerLine = File.ReadLines(csvPath)
                    .First()
                    .Split(',');

                bool sameHeader = headerLine
                    .Select(x => x.Trim())
                    .SequenceEqual(allHeaders.Select(x => x.Trim()));

                if (!sameHeader)
                {
                    csvPath = Path.Combine(
                        Path.GetDirectoryName(csvPath)!,
                        $"{Path.GetFileNameWithoutExtension(csvPath)}_{DateTime.Now:yyyyMMddHHmmss}.csv");

                    writeHeader = true;
                }
            }

            using var writer = new StreamWriter(csvPath, append: !writeHeader);

            if (writeHeader)
            {
                Console.WriteLine($"{DateTime.Now} : [INFO] : Appending headers to the file : {csvPath}");
                await writer.WriteLineAsync(string.Join(",", allHeaders));
            }

            foreach (ExtractionResult result in results)
            {
                string imagePath = result.ImagePath;
                string type = result.Type;
                string contentValues = $"{imagePath},{type},";

                foreach (string keyName in keyNames)
                {
                    string contentValue = result.ContentFound.ContainsKey(keyName)
                        ? result.ContentFound[keyName]
                        : string.Empty;

                    contentValues += $"{contentValue},";
                }

                await writer.WriteLineAsync(contentValues.TrimEnd(','));
            }

            if (!File.Exists(csvPath))
                throw new ArgumentException($"File does not exists : '{csvPath}'");
        }
    }
}
