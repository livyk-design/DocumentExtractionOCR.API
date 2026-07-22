using DocumentExtractionOCR.API.Domain.Models;
using DocumentExtractionOCR.API.Utilities;
using OpenCvSharp;
using Tesseract;

namespace DocumentExtractionOCR.API.Service.TesseractProcesses
{
    public class OcrService
    {
        private readonly string tessPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tessdata");

        public OcrResult Run(Mat img)
        {
            Console.WriteLine($"{DateTime.Now} : Accessing {tessPath}");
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
