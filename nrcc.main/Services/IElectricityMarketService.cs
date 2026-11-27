using nrcc.main.Models;

namespace nrcc.main.Services
{
    public interface IElectricityMarketService
    {
        void Create(string BiddingZone, List<ElectricityMarketDataPoint> timeSeries);
        void Delete(string BiddingZone, DateTime fromTime, DateTime toTime);
        List<ElectricityMarketDataPoint> Retrieve(string BiddingZone, DateTime fromTime, DateTime toTime);
        void Update(string BiddingZone, List<ElectricityMarketDataPoint> timeSeries);
    }
}
