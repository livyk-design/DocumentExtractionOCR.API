namespace DocumentExtractionOCR.API.Domain.Models.JSON
{
    public class RegexIdentifier
    {
        //Name of the field being extracted
        //Example: "claim_id" or "patient_name"
        public string Name { get; set; } = string.Empty;

        //Contains at least one regular expression to extract necessary data
        public List<RegexPattern> Patterns { get; set; } = new List<RegexPattern>();
        public string? DataType { get; set; } = string.Empty;
    }
}
