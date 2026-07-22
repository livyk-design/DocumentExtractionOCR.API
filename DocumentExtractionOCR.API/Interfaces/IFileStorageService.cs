namespace DocumentExtractionOCR.API.Interfaces
{
    public interface IFileStorageService
    {
        Task<string> SaveTemporaryFile(IFormFile file);
        void DeleteFile(string path);
    }
}
