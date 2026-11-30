using NRCC.ElectricalMarket.Models;
using NRCC.Main.Models;

namespace nrcc.main.Services
{
    public interface IElectricityMarketService
    {
        ResponseState Create(string BiddingZone, List<BiddingZoneState> timeSeries);
        void Delete(BiddingZoneEnum BiddingZone, DateTime fromTime, DateTime toTime);
        ResponseState<List<BiddingZoneState>> Retrieve(string BiddingZone, DateTime fromTime, DateTime toTime);
        void Update(BiddingZoneEnum BiddingZone, List<BiddingZoneState> timeSeries);
    }
}
