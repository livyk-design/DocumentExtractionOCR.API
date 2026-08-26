using DocumentExtractionOCR.API.Enums;
using System;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography;

namespace DocumentExtractionOCR.API.Application.Validation
{
    public class FileTypeDetector(ILogger<FileTypeDetector> logger)
    {
        private readonly ILogger<FileTypeDetector> _logger = logger;

        private static readonly Dictionary<FileExtensions, string[]> AllowedExtensions = new()
        {
            [FileExtensions.Pdf] = [".pdf"],
            [FileExtensions.Png] = [".png"],
            [FileExtensions.Jpeg] = [".jpg", ".jpeg"],
            [FileExtensions.Tiff] = [".tif", ".tiff"]
        };

        private static readonly Dictionary<FileExtensions, byte[][]> FileSignatures = new()
        {
            [FileExtensions.Pdf] =
            [
                [0x25, 0x50, 0x44, 0x46, 0x2D]
            ],

            [FileExtensions.Png] =
            [
                [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]
            ],

            [FileExtensions.Jpeg] =
            [
                [0xFF, 0xD8, 0xFF]
            ],

            [FileExtensions.Tiff] =
            [
                [0x49, 0x49, 0x2A, 0x00],
                [0x4D, 0x4D, 0x00, 0x2A]
            ]
        };

        public async Task<bool> Validate(
            string filepath,
            CancellationToken ct = default)
        {
            string filename = Path.GetFileName(filepath);

            string extension = Path.GetExtension(filepath)
                .ToLowerInvariant();

            var extensionType = AllowedExtensions
                .FirstOrDefault(e =>
                    e.Value.Contains(
                        extension,
                        StringComparer.OrdinalIgnoreCase))
                .Key;

            if (extensionType == FileExtensions.Unsupported)
            {
                _logger.LogError(
                    "Unsupported file extension : {FileName}",
                    filename);

                return false;
            }

            byte[][] signatures = FileSignatures.TryGetValue(
                extensionType,
                out byte[][]? foundSignatures)
                    ? foundSignatures
                    : [];

            if (signatures is null || signatures.Length == 0)
            {
                _logger.LogError(
                    "Signature was not configured for this file extension : {FileName}",
                    filename);

                return false;
            }

            if (filepath.Length < signatures.Length)
            {
                // Reject the upload if the entire file contains fewer than they bytes of the signature.
                // Example because %PDF- is five bytes, we are expecting a valid file to be larger than 5 bytes
                return false;
            }

            int maxLength = signatures.Max(signature => signature.Length);

            FileInfo fileInfo = new FileInfo(filepath);

            if (fileInfo.Length < maxLength)
            {
                _logger.LogError(
                    "File is too small to contain a valid signature : {FileName}",
                    filename);

                return false;
            }

            byte[] actualSignature = new byte[maxLength];

            await using Stream stream = File.OpenRead(filepath);

            int bytesRead = await stream.ReadAsync(actualSignature, ct);

            bool matches = signatures.Any(signature =>
                bytesRead >= signature.Length &&
                actualSignature
                    .Take(signature.Length)
                    .SequenceEqual(signature));

            if (!matches)
            {
                _logger.LogError(
                    "File signature does not match extension : {FileName}",
                    filename);

                return false;
            }

            return true;
            //return bytesRead == signatures.Length && matches;
        }
    }
}
