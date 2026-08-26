//using DocumentExtractionOCR.API.Domain.Models;
//using OpenCvSharp;

//namespace DocumentExtractionOCR.API.Service.OpenCvProcesses
//{
//    public class OpenCvValidation
//    {
//        public static ImageAnalysisResult Analyze(Mat cleaned)
//        {
//            if (cleaned.Empty())
//            {
//                return new ImageAnalysisResult
//                {
//                    IsReady = false,
//                    Score = 0,
//                    Reasons = ["The image is empty.]"]
//                };
//            }

//            using Mat gray = ToGray(cleaned);

//            double blur = CalculateBlur(gray);
//            double contrast = CalculateContrast(gray);
//            double foregroundRatio = CalculateForegroundRatio(gray);
//            double skew = EstimateSkewAngle(gray);

//            List<string> reasons = [];
//            double score = 100;

//            if (gray.Width < 1200)
//            {
//                score -= 15;
//                reasons.Add($"Image width is low: {gray.Width}px.");
//            }
//            if (blur < 80)
//            {
//                score -= 30;
//                reasons.Add($"Text may be blurry. Blur score: {blur:F1}.");
//            }

//            if (contrast < 30)
//            {
//                score -= 20;
//                reasons.Add($"Contrast may be too low. Contrast score: {contrast:F1}.");
//            }

//            if (foregroundRatio < 0.003)
//            {
//                score -= 25;
//                reasons.Add("Very little foreground content was found.");
//            }
//            else if (foregroundRatio > 0.50)
//            {
//                score -= 20;
//                reasons.Add("Too much dark content or noise was found.");
//            }

//            if (Math.Abs(skew) > 3)
//            {
//                score -= 15;
//                reasons.Add($"The document is skewed by about {skew:F1} degrees.");
//            }

//            if (textComponents < 20)
//            {
//                score -= 20;
//                reasons.Add(
//                    $"Only {textComponents} possible text components were detected.");
//            }

//            score = Math.Clamp(score, 0, 100);

//            return new ImageAnalysisResult
//            {
//                IsReady =
//                    score >= 70 &&
//                    blur >= 60 &&
//                    foregroundRatio >= 0.003 &&
//                    textComponents >= 10,
//                                Score = score,
//                BlurScore = blur,
//                ContrastScore = contrast,
//                ForegroundRatio = foregroundRatio,
//                SkewAngle = skew,
//                EstimatedTextComponents = textComponents,
//                Reasons = reasons
//            };
//        }
//    }
//}
