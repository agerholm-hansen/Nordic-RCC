using NRCC.ElectricalMarket.Models;
using NRCC.Main.Models;

namespace nrcc.main.Services
{
    public interface IElectricityMarketService
    {
        ResponseState Create(string BiddingZone, List<BiddingZoneState> timeSeries);
        ResponseState Delete(string BiddingZone, DateTime fromTime, DateTime toTime);
        ResponseState<List<BiddingZoneState>> Retrieve(string BiddingZone, DateTime fromTime, DateTime toTime);
        ResponseState Update(string BiddingZone, List<BiddingZoneState> timeSeries);
    }
}
