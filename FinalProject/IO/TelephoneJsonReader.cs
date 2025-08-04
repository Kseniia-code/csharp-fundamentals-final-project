using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace FinalProject.IO;

internal class TelephoneJsonReader : ITelephoneReader
{
    private readonly ILogger<ITelephoneReader> logger;

    public TelephoneJsonReader(ILogger<ITelephoneReader> logger)
    {
        this.logger = logger;
    }

    public bool CanRead(string filePath)
    {
        return filePath.EndsWith(".json", StringComparison.InvariantCultureIgnoreCase);
    }

    public ITelephone[] Read(string filePath)
    {
        try
        {
            string json = File.ReadAllText(filePath);

            var settings = new JsonSerializerSettings
            {
                Converters = new List<JsonConverter> { new TelephoneConverter() },
                Formatting = Newtonsoft.Json.Formatting.Indented,
                ContractResolver = new DefaultContractResolver
                {
                    NamingStrategy = new CamelCaseNamingStrategy()
                }
            };

            var telephones = JsonConvert.DeserializeObject<ITelephone[]>(json, settings);

            logger.LogInformation("{TelephonesCount} telephones are fetched from {FilePath}", telephones.Length, filePath);

            return telephones;
        }

        catch (Exception ex)
        {
            logger.LogWarning(ex, "An error occurred while trying to read content from file: {FilePath}", filePath);
        }

        return Array.Empty<ITelephone>();
    }
}
