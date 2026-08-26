using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentExtractionOCR.API.Domain.Models
{
    public class ExtractionResult
    {
        //Either full path or filename depending on if we uploaded directory path or file
        public string ImagePath { get; set; } = string.Empty;
        public string ExportFilePath { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        //Key: Name of the data field, Value: The data we found for that field
        public Dictionary<string, string> ContentFound { get; set; } = [];
    }
}
