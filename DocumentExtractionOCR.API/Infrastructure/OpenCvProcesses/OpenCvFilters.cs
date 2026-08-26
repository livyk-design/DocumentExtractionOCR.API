using OpenCvSharp;

namespace DocumentExtractionOCR.API.Infrastructure.OpenCvProcesses
{
    public class OpenCvFilters
    {
        public static class CommonMats
        {
            public static Mat ToGray(Mat input)
            {
                if (input.Channels() == 1)
                    return input.Clone();

                Mat gray = new Mat();

                Cv2.CvtColor(input, gray, ColorConversionCodes.BGR2GRAY);

                return gray;
            }
            public static Mat NormalizeContrast(Mat input)
            {
                Mat output = new Mat();

                using var clahe = Cv2.CreateCLAHE(
                    clipLimit : 2.0,
                    tileGridSize: new Size(8,8));

                clahe.Apply(input, output);

                return output;
            }
            public static Mat GaussianBlur(Mat input)
            {
                Mat output = new Mat();
                Cv2.GaussianBlur(input, output, new Size(3, 3), 0);
                return output;
            }
            public static Mat MedianBlur(Mat input)
            {
                Mat output = new Mat();
                Cv2.MedianBlur(input, output, 3);
                return output;
            }
            public static Mat Upscale(Mat input, double scale = 2.0)
            {
                Mat output = new Mat();
                Cv2.Resize(input, output, new Size(), scale, scale, InterpolationFlags.Cubic);
                return output;
            }
            public static Mat Threshold(Mat input)
            {
                Mat result = new Mat();
                Cv2.AdaptiveThreshold(input, result, 255, AdaptiveThresholdTypes.GaussianC, ThresholdTypes.Binary, 31, 2);
                return result;
            }
        }
        public static Mat Basic_Gaussian(Mat input)
        {
            Mat blur = CommonMats.GaussianBlur(input);

            Mat result = new Mat();
            Cv2.Threshold(blur, result, 0, 255, ThresholdTypes.Otsu);

            return result;
        }
        public static Mat Basic_Median(Mat input)
        {
            Mat blur = CommonMats.MedianBlur(input);

            Mat result = new Mat();
            Cv2.Threshold(blur, result, 0, 255, ThresholdTypes.Otsu);

            return result;
        }

        public static Mat Adaptive(Mat input)
        {
            return CommonMats.Threshold(input);
        }

        public static Mat UpscaleThenThreshold(Mat input)
        { 
            Mat upscaled = CommonMats.Upscale(input, 2.0);

            return CommonMats.Threshold(upscaled);
        }
    }
}
