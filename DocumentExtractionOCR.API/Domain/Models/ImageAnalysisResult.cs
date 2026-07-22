namespace DocumentExtractionOCR.API.Domain.Models
{
    public sealed class ImageAnalysisResult
    {
        public bool IsReady { get; init; }
        public double Score { get; init; }
        public double BlurScore { get; init; }
        public double ContrastScore { get; init; }
        public double SkewAngle { get; init; }
        public int EstimatedTextComponents { get; init; }
        public List<string> Reasons { get; init; } = [];
    }
}
