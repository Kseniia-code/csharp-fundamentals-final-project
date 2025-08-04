using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class TelephoneConverter : JsonConverter
{
    public override bool CanConvert(Type objectType)
    {
        return objectType == typeof(ITelephone);
    }

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        JObject jo = JObject.Load(reader);
        if (jo["range"] != null) // Radiophone has the 'range' property
        {
            return jo.ToObject<Radiophone>(serializer);
        }
        else // Otherwise, it's a MobilePhone
        {
            return jo.ToObject<MobilePhone>(serializer);
        }
    }

    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
       throw new NotImplementedException();
    }
}