using DocumentExtractionOCR.API.Interfaces;

namespace DocumentExtractionOCR.API.Service
{
    public class FileStorageService : IFileStorageService
    {
        public async Task<string> SaveTemporaryFile(IFormFile file)
        {
            var allowedExtension = new[] { ".png", ".jpg", ".jpeg", ".tiff", ".tif" };
            var extension = Path.GetExtension(file.FileName).ToLower();

            var tempDirectory = Path.Combine(Path.GetTempPath(), "DocumentExtraction");

            if (!allowedExtension.Contains(extension))
            {
                throw new Exception("Unsupported file type");
            }

            Directory.CreateDirectory(tempDirectory);

            string fileName = $"{Guid.NewGuid()}_{file.FileName}";

            string filePath = Path.Combine(tempDirectory, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return filePath;
        }
        public void DeleteFile(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}
