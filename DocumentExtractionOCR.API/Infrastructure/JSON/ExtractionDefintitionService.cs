using DocumentExtractionOCR.API.Domain.Models.JSON;

namespace DocumentExtractionOCR.API.Infrastructure.JSON
{
    public class ExtractionDefintitionService
    {
        public ExtractionDefinition LoadDefintiton(string jsonPath)
        {
            return ConfigLoader.Load<ExtractionDefinition>(jsonPath);
        }
        public IEnumerable<ExtractionDefinition> LoadDefinitions(IEnumerable<string> jsonPaths)
        {
            foreach (string jsonPath in jsonPaths)
            {
                yield return LoadDefintiton(jsonPath);
            }
        }
    }
}
