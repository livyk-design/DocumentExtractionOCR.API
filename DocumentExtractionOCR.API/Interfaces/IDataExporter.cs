using DocumentExtractionOCR.API.Domain.Models;
using DocumentExtractionOCR.API.Infrastructure.Export;


namespace DocumentExtractionOCR.API.Interfaces
{
    public interface IDataExporter
    {
        //To be used to create csv and excel files
        Task<string> Create(ExportData exportData, string outputPath);
     
    }
}
