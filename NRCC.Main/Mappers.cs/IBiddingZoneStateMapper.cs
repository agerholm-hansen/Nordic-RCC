using NRCC.Storage.Models;
using NRCC.ElectricalMarket.Models;

namespace NRCC.Main.Mappers
{
    public interface IBiddingZoneStateMapper
    {
        List<ElectricalMarketDatapointStorageRecord> MapToStorage(List<BiddingZoneSource> timeSeries);
        ElectricalMarketDatapointStorageRecord MapToStorage(BiddingZoneSource datapoint);
        List<BiddingZoneSource> MapToBusiness(List<ElectricalMarketDatapointStorageRecord> timeSeries);
        BiddingZoneSource MapToBusiness(ElectricalMarketDatapointStorageRecord datapoint);
    }
}
