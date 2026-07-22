using OpenCvSharp;
using Tesseract;

namespace DocumentExtractionOCR.API.Utilities
{
    internal static class ImageConverter
    {
        public static Pix MatToPix(Mat mat)
        {
            Cv2.ImEncode(".png", mat, out byte[] bytes);

            return Pix.LoadFromMemory(bytes);
        }
    }
}
