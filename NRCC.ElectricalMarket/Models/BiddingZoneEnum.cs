using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using NRCC.ElectricalMarket.Helpers;

namespace NRCC.ElectricalMarket.Models
{
    [JsonConverter(typeof(DefeaultingJsonStringEnumConverter<BiddingZoneEnum>))]
    public enum BiddingZoneEnum
    {
        Unknown = 0,
        ZoneA = 1,
        ZoneB = 2,
        ZoneC = 3,
        ZoneD = 4,
        ZoneE = 5
    }
}
