using System.Text.Json;

namespace DocumentExtractionOCR.API.Service.JSON
{
    public static class ConfigLoader
    {
        private static readonly JsonSerializerOptions _options = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public static T Load<T>(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException($"Configuration file not found : {path}");

            Console.WriteLine($"Loading config from: {path}");

            string json = File.ReadAllText(path);

            T? config = JsonSerializer.Deserialize<T>(json, _options);

            return config == null
                ? throw new InvalidOperationException("Failed to deserialize configuration")
                : config;
        }
    }
}
