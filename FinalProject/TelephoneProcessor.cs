using FinalProject.IO;
using Microsoft.Extensions.Logging;

namespace FinalProject;

internal class TelephoneProcessor
{
    private readonly ILogger<TelephoneProcessor> logger;
    private readonly List<ITelephoneReader> readers;
    private readonly ITelephoneWriter writer;

    public TelephoneProcessor(List<ITelephoneReader> readers, ITelephoneWriter writer, ILogger<TelephoneProcessor> logger)
    {
        this.readers = readers;
        this.writer = writer;
        this.logger = logger;
    }

    public void Process(string[] files, string outputDirectory)
    {
        var telephones = new List<ITelephone>();
        foreach (var filePath in files)
        {
            foreach(var reader in readers)
            {
                if(reader.CanRead(filePath))
                {
                    var result = reader.Read(filePath);
                    telephones.AddRange(result);

                    break;
                }
            }
        }

        var targetRadiophones = telephones.OfType<Radiophone>()
            .Where(radiophone => radiophone.PresenceOfAnsweringMachine == true);

        var targetMobilePhones = telephones.OfType<MobilePhone>();

        var allPhones = targetRadiophones.Concat<ITelephone>(targetMobilePhones).ToArray();

        Array.Sort(allPhones);

        if (allPhones.Length == 0)
        {
            logger.LogInformation("No phones suitable for reporting.");

            return;
        }

        writer.Write(allPhones.ToList(), outputDirectory);
    }
}
