using DocumentExtractionOCR.API.Domain.Models;
using DocumentExtractionOCR.API.Utilities;
using OpenCvSharp;
using Tesseract;

namespace DocumentExtractionOCR.API.Infrastructure.TesseractProcesses
{
    public class OcrService (ILogger<OcrService> logger)
    {
        private readonly string tessPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tessdata");

        private readonly ILogger<OcrService> _logger = logger;

        public OcrResult Run(Mat img)
        {
            _logger.LogInformation(
                "Accessing {TessPath} to use Tesseract processes",
                tessPath);

            using var engine = new TesseractEngine(tessPath, "eng", EngineMode.LstmOnly);

            using var pix = ImageConverter.MatToPix(img);
            using var page = engine.Process(pix);

            return new OcrResult
            {
                Text = page.GetText(),
                Confidence = OcrEvaluator.GetAverageConfidence(page)
            };
        }
    }
}
