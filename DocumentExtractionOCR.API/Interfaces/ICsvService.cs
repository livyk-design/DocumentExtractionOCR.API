using DocumentExtractionOCR.API.Domain.Models;

namespace DocumentExtractionOCR.API.Interfaces
{
    public interface ICsvService
    {
        Task CreateCsvFiles(List<ExtractionResult> results);
    }
}
