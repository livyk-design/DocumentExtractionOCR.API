namespace DocumentExtractionOCR.API.Enums
{
    /// <summary>
    /// This is so that we can check for the signature for each file to determine if it really is its file extension
    /// Example: check Pdf for PDF signature
    /// </summary>
    public enum FileExtensions
    {
        Pdf,
        Png,
        Jpeg,
        Tiff,
        Unsupported
    }
}
