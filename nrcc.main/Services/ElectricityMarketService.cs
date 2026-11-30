using nrcc.main.Models;

namespace nrcc.main.Services
{
    public class ElectricityMarketService : IElectricityMarketService
    {
        public void Create(string BiddingZone, List<BiddingZoneState> timeSeries)
        {
        }

        public List<BiddingZoneState> Retrieve(string BiddingZone, DateTime fromTime, DateTime toTime)
        {
            return new List<BiddingZoneState>();
        }

        public void Update(string BiddingZone, List<BiddingZoneState> timeSeries)
        {
        }

        public void Delete(string BiddingZone, DateTime fromTime, DateTime toTime)
        {
        }
    }
}
