namespace DocumentExtractionOCR.API.Interfaces
{
    public interface IPdfTextExtractor
    {
        bool TryExtractText(string filePath, out string pdfText);
    }
}
