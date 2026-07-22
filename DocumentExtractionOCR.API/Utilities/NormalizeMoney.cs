using System.Globalization;
using System.Text.RegularExpressions;

namespace DocumentExtractionOCR.API.Utilities
{
    public class NormalizeMoney
    {
        public static string Format(string text)
        {
            text = text.TrimStart()
                       .TrimEnd()
                       .Replace("$", "");

            //Convert "1234 00" => "1234.00"
            Regex r = new Regex(@"(?<=\d)\s+(?=\d{2})");

            text = r.Replace(text, ".");

            //Convert 12,345.67 => 12345.67
            //Convert 12.345.67 => 12345.67
            Match match = Regex.Match(
                text,
                @"^(?<whole>[0-9.,]+)[.,](?<decimal>\d{2})$");

            text = match.Success
                ? $"{Regex.Replace(match.Groups["whole"].Value, @"[.,]", "")}.{match.Groups["decimal"].Value}"
                : text;

            // Remove OCR spaces only from this extracted value.
            text = Regex.Replace(text, @"\s+", "");

            if (decimal.TryParse(
                text,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out decimal amount))
            {
                return amount.ToString("0.00");
            }

            //Couldn't normalize so we are returning the original value
            return text;
            
        }
    }
}
