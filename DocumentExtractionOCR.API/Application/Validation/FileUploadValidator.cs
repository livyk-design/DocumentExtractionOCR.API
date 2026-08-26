using DocumentExtractionOCR.API.Enums;

namespace DocumentExtractionOCR.API.Application.Validation
{
    public sealed class FileUploadValidator(
        FileTypeDetector detector,
        ILogger<FileUploadValidator> logger)
    {
        private readonly FileTypeDetector _detector = detector;

        private readonly ILogger<FileUploadValidator> _logger = logger;

        private const long MaximumFileSize = 20 * 1024 * 1024; //20 MB

        public async Task<bool> Validate(string filepath)
        {
            string filename = Path.GetFileName(filepath);

            if (new FileInfo(filepath).Length > MaximumFileSize)
            {
                _logger.LogError(
                    "File exceeds maximum file size of 20 MB : {FileName}",
                    filename);

                return false;
            }

            if (!await _detector.Validate(filepath))
            {
                _logger.LogError(
                    "Invalid file extension : {FileName}",
                    filename);

                return false;
            }

            return true;
        }
    }
}
