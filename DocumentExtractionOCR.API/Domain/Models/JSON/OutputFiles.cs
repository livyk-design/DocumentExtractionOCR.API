namespace DocumentExtractionOCR.API.Domain.Models.JSON
{
    public class OutputFiles
    {
        //List of extraction defintions JSON files to load for this document type
        public List<OutputFile> Files { get; set; } = new List<OutputFile>();
    }
}
