using System.Text.Json.Serialization;

namespace NRCC.Storage.Models
{
    public class MasterdataConfig
    {
        public MasterdataConfig()
        {
            BiddingZones = new List<string>();
        }

        [JsonPropertyName("biddingZones")]
        public List<string> BiddingZones { get; set; }
    }
}
