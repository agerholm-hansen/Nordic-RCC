using NRCC.ElectricalMarket.Models;

namespace nrcc.main.Services
{
    public interface IElectricityMarketService
    {
        void Create(BiddingZoneEnum BiddingZone, List<BiddingZoneState> timeSeries);
        void Delete(BiddingZoneEnum BiddingZone, DateTime fromTime, DateTime toTime);
        List<BiddingZoneState> Retrieve(BiddingZoneEnum BiddingZone, DateTime fromTime, DateTime toTime);
        void Update(BiddingZoneEnum BiddingZone, List<BiddingZoneState> timeSeries);
    }
}
