using NRCC.ElectricalMarket.Models;
using NRCC.Main.Models;

namespace NRCC.Main.Services
{
    public interface IElectricityMarketService
    {
        ResponseState<List<string>> GetBiddingZoneMasterdata();
        ResponseState Create(string BiddingZone, List<BiddingZoneSource> timeSeries);
        ResponseState Delete(string BiddingZone, DateTime fromTime, DateTime toTime);
        ResponseState<List<BiddingZoneSource>> Retrieve(string BiddingZone, DateTime fromTime, DateTime toTime);
        ResponseState Update(string BiddingZone, List<BiddingZoneSource> timeSeries);
        ResponseState Update(string fromBiddingZone, string toBiddingZone, BiddingZoneFlowRequest flowRequest);
    }
}
