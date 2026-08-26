using DocumentExtractionOCR.API.Domain.Models;
using DocumentExtractionOCR.API.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocumentExtractionOCR.API.Controllers
{
    // Requires the user to be authenticated before accessing this endpoint
    [Authorize(Policy = "CanProcessDocuments")]
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentController : ControllerBase
    {
        private readonly DocumentService _documentService;
        
        public DocumentController(DocumentService documentService)
        {
            _documentService = documentService;
        }

        // Uploading a single file
        [HttpPost("extract-file")]
        // Specifies that this endpoint accepts multipart/form-data, typically for file uploads and form fields
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Extract(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded");

            List<ExtractionResult> results = await _documentService.ProcessUploadedFileAsync(file);

            return Ok(results);
        }

        // Uploading a directory link for the script to process every file from that directory
        [HttpPost("extract-directory")]
        public async Task<IActionResult> ExtractDirectory([FromQuery] string directoryPath)
        {
            try
            {
                if (string.IsNullOrEmpty(directoryPath))
                    return BadRequest("Empty directory path");

                List<ExtractionResult> results = await _documentService.ProcessDirectory(directoryPath);

                return Ok(results);
            }
            catch (DirectoryNotFoundException ex)
            {
                return BadRequest($"Directory invalid : {ex.Message}");
            }
        }
    }
}
