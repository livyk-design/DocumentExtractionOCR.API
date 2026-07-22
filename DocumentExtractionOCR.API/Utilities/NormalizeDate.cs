using System.Globalization;
using System.Text.RegularExpressions;

namespace DocumentExtractionOCR.API.Utilities
{
    public class NormalizeDate
    {
        public static string Format(string text)
        {
            text = CleanDateText(text);

            string[] acceptedFormats = AcceptedFormats();

            if (TryParseDate(text, acceptedFormats, out DateTime date))
            {
                return date.ToString("yyyy-MM-dd");
            }

            return text;
        }
        private static string CleanDateText(string text)
        {
            text = text.Trim();

            //In case if the character might have looked incorrect
            text = text.Replace(",", " ")
                       .Replace("~", "-")
                       .Replace("\\", "/");

            //Collapse multiple spaces
            text = Regex.Replace(text, @"\s+", " ");

            // Remove spaces around separators
            text = Regex.Replace(text, @"\s*/\s*", "/");
            text = Regex.Replace(text, @"\s*-\s*", "-");

            text = Regex.Replace(
                text,
                @"(\d{1,2})(st|nd|rd|th)\b",
                "$1",
                RegexOptions.IgnoreCase);

            return text;
        }

        private static string[] AcceptedFormats()
        {
            return
            [
                "M/d/yyyy",
                "MM/dd/yyyy",
                "M/d/yy",
                "MM/dd/yy",

                "M-d-yyyy",
                "MM-dd-yyyy",
                "M-d-yy",
                "MM-dd-yy",

                "yyyy-MM-dd",
                "yyyy/MM/dd",

                "d MMM yyyy",
                "dd MMM yyyy",
                "d MMMM yyyy",
                "dd MMMM yyyy",

                "MMM d yyyy",
                "MMM dd yyyy",
                "MMMM d yyyy",
                "MMMM dd yyyy",

                "MMM d yyyy",
                "MMM dd yyyy",
                "MMMM d yyyy",
                "MMMM dd yyyy",

                "d MMM yyyy",
                "dd MMM yyyy",
                "d MMMM yyyy",
                "dd MMMM yyyy",
            ];
        }
        private static bool TryParseDate(
            string text,
            string[] acceptedFormats,
            out DateTime parsedDate)
        {
            return
                DateTime.TryParseExact(
                    text,
                    acceptedFormats,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.AllowWhiteSpaces,
                    out parsedDate)
                ||
                DateTime.TryParse(
                    text,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.AllowWhiteSpaces,
                    out parsedDate);
        }
    }
}
