namespace DocumentExtractionOCR.API.Domain.Models.JSON
{
    public class OutputFile
    {
        //Path of the extraction definition JSON file
        //Example: "EOB_claim_summary.json"
        public string JsonName { get; set; } = string.Empty;
    }
}
