using DocumentExtractionOCR.API.Domain.Models;
using DocumentExtractionOCR.API.Domain.Models.JSON;
using DocumentExtractionOCR.API.Service.JSON;
using DocumentExtractionOCR.API.Utilities;
using Microsoft.AspNetCore.Hosting;
using System;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace DocumentExtractionOCR.API.Service
{
    public class DataExtractionService(
        ExtractionDefintitionService loader,
        ConfigService configService,
        IWebHostEnvironment environment)
    {
        private readonly ExtractionDefintitionService _loader = loader;
        private readonly ConfigService _configService = configService;
        private readonly IWebHostEnvironment _environment = environment;

        public List<ExtractionResult> Extract(string imagePath, string text)
        {
            var results = new List<ExtractionResult>();

            var type = _configService.DetectDocumentType(text)
                ?? throw new Exception("Type could not be found");

            Console.WriteLine($"{DateTime.Now} : [INFO] : Detected type : {type.Type}");

            foreach (var file in type.Outputs.Files)
            {
                var configPath = Path.Combine(_environment.ContentRootPath, "Domain", "Configuration", file.JsonName);

                Console.WriteLine($"{DateTime.Now} : [INFO] : Using JSON path : {configPath}");

                var fields = new Dictionary<string, string>();

                var definition = _loader.LoadDefintiton(configPath);

                //Get CSV name from the extraction definition
                string csvPath = definition.CsvFileName;

                if (string.IsNullOrWhiteSpace(csvPath))
                    throw new ArgumentException("CSV path is empty");

                csvPath = csvPath.EndsWith(".csv") ? csvPath : $"{csvPath}.csv";

                Console.WriteLine($"{DateTime.Now} : [INFO] : Found csv : {csvPath}");

                foreach (var identifier in definition.RegexIdentifiers)
                {
                    Console.WriteLine($"{DateTime.Now} : [INFO] : Searching for : {identifier.Name}");
                    var matches = identifier.Patterns
                        .SelectMany(x =>
                            ExtractMatches(text, x))
                        .ToList();

                    //Reporting if there are zero matches, 1 matches, 2 matches, etc.
                    Console.WriteLine($"{DateTime.Now} : [INFO] : Found {matches.Count} "
                        + $"{(matches.Count == 1 ? "match" : "matches")}");

                    if (matches.Count > 0)
                    {
                        string match = matches[0];

                        string? dataType = identifier.DataType?.ToLower();

                        if (dataType == "date")
                        {
                            Console.WriteLine($"{DateTime.Now} : Attempting to reformat date : {match}");
                            match = NormalizeDate.Format(match);
                        }
                        else if (dataType == "money")
                        {
                            Console.WriteLine($"{DateTime.Now} : [INFO] : Attempting to reformat money : {match}");
                            match = NormalizeMoney.Format(match);
                        }
                        else
                        {
                            Console.WriteLine($"{DateTime.Now} : [INFO] : Nothing to re-format : {match}");
                        }

                        //Wrapping text containing a comma in double quotes, so it doesn't interfere with how data is delimited in csv
                        match = match.Contains(',') ? $"\"{match}\"" : match;

                        //Replacing new line characters, so it doesn't interfere with how data is delimited in csv
                        match = match.Replace("\n", " ");

                        //Trimming the spaces from beginning and end so that it is more uniform
                        match = match.TrimStart().TrimEnd();

                        Console.WriteLine($"{DateTime.Now} : [INFO] : We will be choosing this match : {match}");

                        fields.Add(identifier.Name, match);

                        continue;
                    }

                    fields.Add(identifier.Name, string.Empty);
                }

                results.Add(new ExtractionResult
                {
                    ImagePath = imagePath,
                    CSVPath = csvPath,
                    Type = type.Type,
                    ContentFound = fields
                });
            }

            return results;
        }
        private IEnumerable<string> ExtractMatches(string text, RegexPattern pattern)
        {
            foreach (Match match in Regex.Matches(text, pattern.Regex, RegexOptions.IgnoreCase | RegexOptions.Singleline))
            {
                if (pattern.Extract_Group > 0 && match.Groups.Count > pattern.Extract_Group)
                    yield return match.Groups[pattern.Extract_Group].Value;

                else
                    yield return match.Value;
            }
        }
    }
}
