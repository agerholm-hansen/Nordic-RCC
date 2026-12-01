using NRCC.ElectricalMarket.Models;
using NRCC.Main.Models;

namespace NRCC.Main.Services
{
    public interface IElectricityMarketService
    {
        ResponseState<List<string>> GetBiddingZoneMasterdata();
        ResponseState Create(string biddingZone, List<BiddingZoneSource> timeSeries);
        ResponseState Delete(string biddingZone, DateTime fromTime, DateTime toTime);
        ResponseState<List<BiddingZoneSource>> Retrieve(string biddingZone, DateTime fromTime, DateTime toTime);
        ResponseState Update(string biddingZone, BiddingZoneSource datapoint);
        ResponseState Update(string biddingZone, BiddingZoneFlowRequest flowRequest);
    }
}
