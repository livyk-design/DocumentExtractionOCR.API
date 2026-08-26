using DocumentExtractionOCR.API.Domain.Models;
using DocumentExtractionOCR.API.Infrastructure.OpenCvProcesses;
using DocumentExtractionOCR.API.Interfaces;
using OpenCvSharp;
using System.Runtime.CompilerServices;

namespace DocumentExtractionOCR.API.Infrastructure.TesseractProcesses
{
    public class DocumentProcessor : IOcrProcessor
    {
        private readonly OcrService _ocrService;

        public DocumentProcessor(OcrService ocrService)
        {
            _ocrService = ocrService;
        }

        public string Process(string imagePath)
        {
            Mat input = OpenCvFilters.CommonMats.ToGray(Cv2.ImRead(imagePath));

            var attempts = new List<OcrResult>
            {
                _ocrService.Run(OpenCvFilters.Basic_Gaussian(input)),
                _ocrService.Run(OpenCvFilters.Basic_Median(input)),
                _ocrService.Run(OpenCvFilters.Adaptive(input)),
                _ocrService.Run(OpenCvFilters.UpscaleThenThreshold(input))
            };

            var best = OcrEvaluator.GetBest(attempts);

            if (!best.IsValid)
                throw new Exception("OCR failed");

            return best.Text;
        }
    }
}
