using nrcc.storage.Models;
using NRCC.ElectricalMarket.Models;

namespace NRCC.Main.Mappers
{
    public interface IBiddingZoneStateMapper
    {
        List<ElectricalMarketDatapointStorageRecord> MapToStorage(List<BiddingZoneState> timeSeries);
        List<BiddingZoneState> MapToBusiness(List<ElectricalMarketDatapointStorageRecord> timeSeries);
    }
}
