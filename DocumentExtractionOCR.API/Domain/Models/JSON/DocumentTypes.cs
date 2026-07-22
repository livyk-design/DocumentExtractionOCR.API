namespace DocumentExtractionOCR.API.Domain.Models.JSON
{
    public class DocumentTypes
    {
        //The type of document this configuration represents
        //Example: "EOB"
        public string Type { get; set; } = string.Empty;

        ///Regular expression used to identify the document type
        public string Regex { get; set; } = string.Empty;

        //Collection of extraction defintion JSON files associated with this document type
        public OutputFiles Outputs { get; set; } = new OutputFiles();
    }
}
