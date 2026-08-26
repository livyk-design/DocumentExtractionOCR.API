using DocumentExtractionOCR.API.Domain.Models.JSON;
using Microsoft.AspNetCore.Server.Kestrel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace DocumentExtractionOCR.API.Infrastructure.JSON
{
    public class ConfigService
    {
        private readonly JsonSerializerOptions _jsonSerializerOptions = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        private readonly ILogger<ConfigService> _logger;
        private readonly List<DocumentTypes> _configs;

        public ConfigService(
            ILogger<ConfigService> logger,
            IWebHostEnvironment environment)
        {
            _logger = logger;

            var configPath = Path.Combine(environment.ContentRootPath, "Domain", "Configuration", "document_types.json");

            _configs = ConfigLoader.Load<List<DocumentTypes>>(configPath);
        }

        public List<DocumentTypes> GetDocumentTypes()
        {
            _logger.LogInformation(
                "Loaded configuration: {Configuration}",
                JsonSerializer.Serialize(_configs, _jsonSerializerOptions));

            return _configs;
        }

        public DocumentTypes? DetectDocumentType(string text)
        {
            foreach (var config in _configs)
            {
                bool isMatch = Regex.IsMatch(
                    text,
                    config.Regex,
                    RegexOptions.IgnoreCase);

                _logger.LogInformation(
                    "Checking document type {DocumentType} with regex {RegexPattern} : Matched : {isMatch}",
                    config.Type,
                    config.Regex,
                    isMatch);
            }

            return _configs.FirstOrDefault(c =>
                Regex.Match(text, c.Regex, RegexOptions.IgnoreCase).Success);
        }
    }
}
