using System.Runtime.CompilerServices;
using FinalProject;
using FinalProject.IO;
using Microsoft.Extensions.Logging;
using Serilog;

class Program
{
    static void Main(string[] args)
    {
        var serilog = new LoggerConfiguration()
            .MinimumLevel.Verbose()
            .WriteTo.File(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "LogFiles", $"{DateTime.Now.Year}-{DateTime.Now.Month}-{DateTime.Now.Day}", "Log.txt"),
                rollingInterval: RollingInterval.Infinite,
                outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level}] {Message}{NewLine}{Exception}")
            .WriteTo.Console()
            .CreateLogger();

        using ILoggerFactory loggerFactory = new LoggerFactory()
            .AddSerilog(serilog);

        var logger = loggerFactory.CreateLogger<Program>();

        var inputFilesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "InputFiles");
        string[] files = null;
        try
        {
            files = Directory.GetFiles(inputFilesPath);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while trying to get files from {DirectoryWithFiles}", inputFilesPath);
            return;
        }
        ITelephoneWriter writer = new TelephoneTextFileWriter(loggerFactory.CreateLogger<ITelephoneWriter>());

        var readers = new List<ITelephoneReader>();
        readers.Add(new TelephoneJsonReader(loggerFactory.CreateLogger<TelephoneJsonReader>()));
        readers.Add(new TelephoneXmlReader(loggerFactory.CreateLogger<TelephoneXmlReader>()));

        var processor = new TelephoneProcessor(readers, writer, loggerFactory.CreateLogger<TelephoneProcessor>());

        try
        {
            var outputFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Results");

            processor.Process(files, outputFile);
        }
        catch (Exception ex)
        {
            logger.LogCritical(ex, "Critical unhandled exception during program execution");

            throw;
        }
    }
}
