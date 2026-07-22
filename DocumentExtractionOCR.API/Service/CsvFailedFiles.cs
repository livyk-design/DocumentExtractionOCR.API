using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace DocumentExtractionOCR.API.Service
{
    public class CsvFailedFiles
    {
        public static void Create(string fileName)
        {
            string processedTime = DateTime.Now.ToString("HH:mm:ss");

            string userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

            string csvPath = Path.Combine(userProfile, $"UnreadableFiles_{DateTime.Now:yyMMdd}.csv");

            FileInfo c = new FileInfo(csvPath);

            bool ifCreated = c.Exists && c.Length > 0;

            using var writer = new StreamWriter(csvPath, true);

            if (!ifCreated)
            {
                writer.WriteLine("Image File,Status,Time Processed");
            }

            writer.WriteLine($"{fileName},FAILURE,{processedTime}");

        }
    }
}
