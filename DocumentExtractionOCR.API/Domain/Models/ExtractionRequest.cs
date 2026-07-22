using DocumentExtractionOCR.API.Domain.Models.JSON;

namespace DocumentExtractionOCR.API.Domain.Models
{
    public class ExtractionRequest
    {
        public string ImagePath { get; set; } = string.Empty;
        
        //The OCR text generated from Tesseract
        public string Text { get; set; } = string.Empty;

        //Tells the extractor which JSON definition to use
        public DocumentTypes Type { get; set; } = new DocumentTypes();
    }
}
