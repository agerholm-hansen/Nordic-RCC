using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using nrcc.main.Helpers;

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
