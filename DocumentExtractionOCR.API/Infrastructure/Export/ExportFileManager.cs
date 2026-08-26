namespace DocumentExtractionOCR.API.Infrastructure.Export
{
    //<summary>
    // Having a while loop here to check if the file is in use, and if it is, we will append a timestamp to the filename to make it unique
    // This is to avoid the issue of the file being in use by another process, which can happen if the file is being opened in Excel or another application
    // This is to prevent any conflicts in a shared environment where multiple people can access the file
    //</summary>
    public class ExportFileManager (ILogger<ExportFileManager> logger)
    {
        private readonly ILogger<ExportFileManager> _logger = logger;

        public async Task<string> BuildPath(string outputPath)
        {
            int timeOut = 60; // Timeout of 1 minute

            while (await IsFileInUse(outputPath, timeOut))
            {
                FileInfo file = new(outputPath);

                string uniqueFileName =
                    $"{Path.GetFileNameWithoutExtension(outputPath)}_" +
                    $"{DateTime.Now:yyyyMMddhhmmss}" +
                    file.Extension;

                outputPath = Path.Combine(file.DirectoryName!, uniqueFileName);

                //Reset to 15 seconds for subsequent checks
                timeOut = 15;
            }

            _logger.LogInformation(
                "File is available. Proceeding with export to: {OutputPath}",
                outputPath);

            return outputPath;
        }
        private async Task<bool> IsFileInUse(string outputPath, int time)
        {
            DateTime timeOut = DateTime.Now.AddSeconds(time);

            try
            {
                while (DateTime.Now < timeOut)
                {
                    try
                    {
                        if (!File.Exists(outputPath))
                        {
                            return false;
                        }

                        using FileStream stream = new FileStream(
                            outputPath,
                            FileMode.Open,
                            FileAccess.ReadWrite,
                            FileShare.None);

                        return false;
                    }
                    catch (IOException)
                    {
                        _logger.LogWarning("The file is currently open in another application. Waiting...");

                        await Task.Delay(1000); // Wait for 10 seconds before retrying
                    }
                }
            }
            catch (TimeoutException)
            {
                _logger.LogWarning(
                    "The file remained in use for more than 1 minute: {OutputPath}",
                    outputPath);

                throw;
            }

            return true;
        }
    }
}
