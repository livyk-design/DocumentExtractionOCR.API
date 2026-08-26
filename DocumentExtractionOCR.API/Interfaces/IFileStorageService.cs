namespace DocumentExtractionOCR.API.Interfaces
{
    public interface IFileStorageService
    {
        Task<string> SaveTemporaryFileAsync(IFormFile file, CancellationToken ct = default);
        Task<string> CopyTemporaryFileAsync(string filePath, CancellationToken ct = default);
        void DeleteFile(string path);
    }
}
