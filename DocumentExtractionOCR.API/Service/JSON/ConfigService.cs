using DocumentExtractionOCR.API.Domain.Models.JSON;
using Microsoft.AspNetCore.Server.Kestrel;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace DocumentExtractionOCR.API.Service.JSON
{
    public class ConfigService
    {
        private static readonly JsonSerializerOptions _jsonSerializerOptions = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        private readonly List<DocumentTypes> _configs;

        public ConfigService(IWebHostEnvironment environment)
        {
            var configPath = Path.Combine(environment.ContentRootPath, "Domain", "Configuration", "document_types.json");

            _configs = ConfigLoader.Load<List<DocumentTypes>>(configPath);
        }
        public List<DocumentTypes> GetDocumentTypes()
        {
            Console.WriteLine(DateTime.Now + " : [INFO] : " +
                JsonSerializer.Serialize(_configs, _jsonSerializerOptions));
            return _configs;
        }

        public DocumentTypes? DetectDocumentType(string text)
        {
            foreach (var config in _configs)
            {
                Console.WriteLine($"Type: {config.Type}");
                Console.WriteLine($"Regex: {config.Regex}");
                Console.WriteLine($"Matched: {Regex.IsMatch(text, config.Regex, RegexOptions.IgnoreCase)}");
            }

            return _configs.FirstOrDefault(c =>
                Regex.Match(text, c.Regex, RegexOptions.IgnoreCase).Success);
        }
    }
}
