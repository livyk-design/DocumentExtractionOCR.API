using DocumentExtractionOCR.API.Interfaces;
using Tesseract;
using UglyToad.PdfPig;

namespace DocumentExtractionOCR.API.Infrastructure.DocumentProcessing
{
    public sealed class PdfPigTextExtractor(
        ILogger<PdfPigTextExtractor> logger)
        : IPdfTextExtractor
    {
        private readonly ILogger<PdfPigTextExtractor> _logger = logger;

        /// <summary>
        /// Instead of using Tesseract OCR we will attempt to extract the text of a PDF
        /// </summary>
        /// <param name="filePath">The path to the PDF file</param>
        /// <param name="text">The extracted PDF text when successful</param>
        /// <returns>
        /// <see langword="true"/> if usable text was extracted; otherwise, <see langword="false"/>
        /// </returns>
        public bool TryExtractText(string filePath, out string text)
        {
            text = string.Empty;

            try
            {
                using PdfDocument document = PdfDocument.Open(filePath);

                text = string.Join(
                    Environment.NewLine,
                    document.GetPages().Select(page => page.Text));
                Console.WriteLine(text);
                Console.ReadLine();
                return IsUsablePdfText(text);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "PdfPig could not parse {FilePath}",
                    filePath);
            }

            return false;
        }
        /// <summary>
        /// Checks whether PDFPig extracted enough meaningful text to make OCR unnecessary
        /// </summary>
        /// <param name="text">The extracted text</param>
        /// /// <returns>
        /// <see langword="true"/> if usable text was extracted; otherwise, <see langword="false"/>.
        /// </returns>
        private static bool IsUsablePdfText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return false;

            string normalizedText = text.Trim();

            // There must be a reasonable amount of actual content
            int letterOrDigitCount = normalizedText.Count(char.IsLetterOrDigit);

            // There must be more than a few isolated characters
            int wordCount = normalizedText
                .Split(
                    [' ', '\r', '\n', '\t'],
                    StringSplitOptions.RemoveEmptyEntries)
                .Count(word => word.Any(char.IsLetterOrDigit));

            // At least 30% of the extracted characters must be letters or numbers,
            // rather than formatting symbols or garbage
            double meaningfulCharacterPercentage = (double)letterOrDigitCount / normalizedText.Length;

            return letterOrDigitCount >= 50
                && wordCount >= 10
                && meaningfulCharacterPercentage >= 0.30;
        }
    }
}
