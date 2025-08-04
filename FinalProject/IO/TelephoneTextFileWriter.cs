using Microsoft.Extensions.Logging;

namespace FinalProject.IO;

internal class TelephoneTextFileWriter : ITelephoneWriter
{
    private readonly ILogger<ITelephoneWriter> logger;

    public TelephoneTextFileWriter(ILogger<ITelephoneWriter> logger)
    {
        this.logger = logger;
    }

    public void Write(List<ITelephone> telephones, string targetDirectory)
    {
        var filePath = Path.Combine(targetDirectory, $"{DateTime.UtcNow:yyyyMMddHHmmss}.txt");

        try
        {
            if (Directory.Exists(targetDirectory) == false)
            {
                Directory.CreateDirectory(targetDirectory);
            }

            using var sw = File.CreateText(filePath);

            var totalPrice = 0.0d;

            foreach (var telephone in telephones)
            {
                sw.WriteLine(telephone);
                totalPrice += telephone.Price;
            }

            sw.WriteLine("Total of all prices is {0}", totalPrice);

            logger.LogInformation("All data has been successfully written to the file {FilePath}", filePath);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unable to write results to file: {FilePath}", filePath);
        }
    }

}
