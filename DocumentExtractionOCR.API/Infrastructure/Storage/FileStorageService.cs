using DocumentExtractionOCR.API.Interfaces;
using Microsoft.Extensions.ObjectPool;

namespace DocumentExtractionOCR.API.Infrastructure.Storage
{
    public class FileStorageService : IFileStorageService
    {
        public async Task<string> CopyTemporaryFileAsync(
            string filePath,
            CancellationToken ct = default)
        {
            string tempFilePath = Path.GetFileName(filePath);

            await using FileStream sourceStream = File.OpenRead(filePath);

            await using FileStream destinationStream = new(
                tempFilePath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None);

            await sourceStream.CopyToAsync(
                destinationStream,
                ct);

            return tempFilePath;
        }
        public async Task<string> SaveTemporaryFileAsync(
            IFormFile file,
            CancellationToken ct = default)
        {
            string tempFilePath = CreateTemporaryFilePath(file.FileName);

            await using FileStream destinationStream = new(
                tempFilePath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None);

            await file.CopyToAsync(
                destinationStream,
                ct);

            return tempFilePath;
        }
        private static string CreateTemporaryFilePath(string origFileName)
        {
            string[] allowedExtensions =
            [
                ".png",
                ".jpg",
                ".tiff",
                ".tif",
                ".pdf"
            ];

            string extension = Path.GetExtension(origFileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
            {
                throw new NotSupportedException(
                    $"Files with the '{extension}' extension are not supported");
            }

            string tempDirectory = Path.Combine(Path.GetTempPath(), "DocumentExtraction");

            Directory.CreateDirectory(tempDirectory);

            return Path.Combine(tempDirectory, $"{Guid.NewGuid():N}{extension}");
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
