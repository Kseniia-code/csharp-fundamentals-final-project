using System.Runtime.Serialization;
using System.Xml;
using Microsoft.Extensions.Logging;

namespace FinalProject.IO;

internal class TelephoneXmlReader : ITelephoneReader
{
    private readonly ILogger<ITelephoneReader> logger;

    public TelephoneXmlReader(ILogger<ITelephoneReader> logger)
    {
        this.logger = logger;
    }

    public bool CanRead(string filePath)
    {
        return filePath.EndsWith(".xml", StringComparison.InvariantCultureIgnoreCase);
    }

    public ITelephone[] Read(string filePath)
    {
        var knownTypes = new List<Type> { typeof(MobilePhone), typeof(Radiophone) };
        var serializer = new DataContractSerializer(typeof(ITelephone[]), knownTypes);

        var deserializedPhones = Array.Empty<ITelephone>();
        try
        {
            using var reader = XmlReader.Create(filePath);

            deserializedPhones = (ITelephone[])serializer.ReadObject(reader);

            logger.LogInformation("{TelephonesCount} telephones are fetched from {FilePath}", deserializedPhones.Length, filePath);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "An error occurred while trying to read content from file: {FilePath}", filePath);
        }

        return deserializedPhones;
    }
}
