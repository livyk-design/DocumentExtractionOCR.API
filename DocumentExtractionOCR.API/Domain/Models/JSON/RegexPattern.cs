namespace DocumentExtractionOCR.API.Domain.Models.JSON
{
    public class RegexPattern
    {
        //Regular expression used to locate the field value
        public string Regex { get; set; } = string.Empty;

        //Capture group containing the value to extract from the regular expression pattern
        //0 should always be replaced
        public int Extract_Group { get; set; } = 0;
    }
}
