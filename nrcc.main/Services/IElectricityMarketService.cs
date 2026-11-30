using nrcc.main.Models;

namespace nrcc.main.Services
{
    public interface IElectricityMarketService
    {
        void Create(string BiddingZone, List<BiddingZoneState> timeSeries);
        void Delete(string BiddingZone, DateTime fromTime, DateTime toTime);
        List<BiddingZoneState> Retrieve(string BiddingZone, DateTime fromTime, DateTime toTime);
        void Update(string BiddingZone, List<BiddingZoneState> timeSeries);
    }
}
