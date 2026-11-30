using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using NRCC.ElectricalMarket.Helpers;

namespace NRCC.ElectricalMarket.Models
{
    [JsonConverter(typeof(DefeaultingJsonStringEnumConverter))]
    public enum BiddingZoneEnum
    {
        Unknown,

        [EnumMember(Value = "Zone-A")]
        ZoneA,

        [EnumMember(Value = "Zone-B")]
        ZoneB,

        [EnumMember(Value = "Zone-C")]
        ZoneC,

        [EnumMember(Value = "Zone-D")]
        ZoneD,

        [EnumMember(Value = "Zone-E")]
        ZoneE
    }
}
