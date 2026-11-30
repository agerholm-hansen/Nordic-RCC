using System.Text.Json;
using System.Text.Json.Serialization;
using NRCC.ElectricalMarket.Models;

namespace NRCC.ElectricalMarket.Helpers
{
    public class DefeaultingJsonStringEnumConverter : JsonConverter<BiddingZoneEnum>
    {
        public override BiddingZoneEnum Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return Enum.TryParse(reader.GetString(), true, out BiddingZoneEnum result) ? result : BiddingZoneEnum.Unknown;
        }

        public override void Write(Utf8JsonWriter writer, BiddingZoneEnum value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString());
        }
    }
}
