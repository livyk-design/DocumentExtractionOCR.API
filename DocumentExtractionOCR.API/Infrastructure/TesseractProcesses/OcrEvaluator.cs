using DocumentExtractionOCR.API.Domain.Models;
using System.Security.Cryptography.X509Certificates;
using Tesseract;

namespace DocumentExtractionOCR.API.Infrastructure.TesseractProcesses
{
    internal static class OcrEvaluator
    {
        public static float GetAverageConfidence(Page page)
        {
            var iterator = page.GetIterator();
            iterator.Begin();

            float total = 0;
            int count = 0;

            do
            {
                var word = iterator.GetText(PageIteratorLevel.Word);
                var confidence = iterator.GetConfidence(PageIteratorLevel.Word);

                if (!string.IsNullOrWhiteSpace(word))
                {
                    total += confidence;
                    count++;
                }
            } while (iterator.Next(PageIteratorLevel.Word));

            return count == 0 ? 0 : total / count;
        }

        public static OcrResult GetBest(List<OcrResult> results)
        {
            return results
                .OrderByDescending(x => x.Confidence)
                .FirstOrDefault();
        }
    }
}
