using DocumentExtractionOCR.API.Infrastructure.JSON;
using Microsoft.AspNetCore.Mvc;

namespace DocumentExtractionOCR.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConfigController : ControllerBase
    {
        private readonly ConfigService _configuration;

        public ConfigController(ConfigService configuration)
        {
            _configuration = configuration;
        }

        [HttpGet("document-types")]
        public IActionResult GetDocumentTypes()
        {
            return Ok(_configuration.GetDocumentTypes());
        }
    }
}
