using System.Text.Json;
using System.Text.Json.Serialization;
using NRCC.ElectricalMarket.Models;

namespace NRCC.ElectricalMarket.Helpers
{
    public class DefeaultingJsonStringEnumConverter<T> : JsonConverter<T> where T : struct, Enum
    {
        public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return Enum.TryParse(reader.GetString(), true, out T result) ? result : default;
        }

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString());
        }
    }
}
