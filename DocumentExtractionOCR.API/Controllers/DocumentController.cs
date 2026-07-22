using DocumentExtractionOCR.API.Domain.Models;
using DocumentExtractionOCR.API.Service;
using DocumentExtractionOCR.API.Service.TesseractProcesses;
using Microsoft.AspNetCore.Mvc;
using OpenCvSharp;

namespace DocumentExtractionOCR.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentController : ControllerBase
    {
        private readonly DocumentService _documentService;
        
        public DocumentController(DocumentService documentService)
        {
            _documentService = documentService;
        }

        [HttpPost("extract-file")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Extract(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded");

            List<ExtractionResult> results = await _documentService.ProcessFile(file);

            return Ok(results);
        }

        [HttpPost("extract-directory")]
        public async Task<IActionResult> ExtractDirectory([FromQuery] string directoryPath)
        {
            if (string.IsNullOrEmpty(directoryPath))
                return BadRequest("Empty directory path");

            else if (!Directory.Exists(directoryPath))
                return BadRequest("Invalid directory");
            
            List<ExtractionResult> results = await _documentService.ProcessDirectory(directoryPath);

            return Ok(results);
        }
    }
}
