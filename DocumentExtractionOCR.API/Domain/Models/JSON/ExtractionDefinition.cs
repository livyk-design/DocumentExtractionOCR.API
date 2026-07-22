namespace DocumentExtractionOCR.API.Domain.Models.JSON
{
    public class ExtractionDefinition
    {
        //Name of the csv file that will be generated from this extraction defintion
        //Example: "claim_summary.csv"
        public string CsvFileName { get; set; } = string.Empty;

        //Collection of fields to extract from the document
        //Each identifier becomes a field or column in the output CSV
        public List<RegexIdentifier> RegexIdentifiers { get; set; } = new List<RegexIdentifier>();
    }
}
