using NRCC.ElectricalMarket.Models;

namespace nrcc.main.Services
{
    public class ElectricityMarketService : IElectricityMarketService
    {
        public void Create(BiddingZoneEnum BiddingZone, List<BiddingZoneState> timeSeries)
        {
        }

        public List<BiddingZoneState> Retrieve(BiddingZoneEnum BiddingZone, DateTime fromTime, DateTime toTime)
        {
            return new List<BiddingZoneState>();
        }

        public void Update(BiddingZoneEnum BiddingZone, List<BiddingZoneState> timeSeries)
        {
        }

        public void Delete(BiddingZoneEnum BiddingZone, DateTime fromTime, DateTime toTime)
        {
        }
    }
}
