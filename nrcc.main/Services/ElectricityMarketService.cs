using nrcc.main.Models;

namespace nrcc.main.Services
{
    public class ElectricityMarketService : IElectricityMarketService
    {
        public void Create(string BiddingZone, List<ElectricityMarketDataPoint> timeSeries)
        {
        }

        public List<ElectricityMarketDataPoint> Retrieve(string BiddingZone, DateTime fromTime, DateTime toTime)
        {
            return new List<ElectricityMarketDataPoint>();
        }

        public void Update(string BiddingZone, List<ElectricityMarketDataPoint> timeSeries)
        {
        }

        public void Delete(string BiddingZone, DateTime fromTime, DateTime toTime)
        {
        }
    }
}
