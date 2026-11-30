using nrcc.storage.Models;
using NRCC.ElectricalMarket.Models;

namespace NRCC.Main.Mappers
{
    public class BiddingZoneStateMapper : IBiddingZoneStateMapper
    {
        public List<ElectricalMarketDatapointStorageRecord> MapToStorage(List<BiddingZoneState> timeSeries)
        {
            return timeSeries.Select(x =>
            {
                return new ElectricalMarketDatapointStorageRecord
                {
                    PointOfTime = x.PointOfTime,
                    ProductionAmount = x.ProductionUnits,
                    ConsumptionAmount = x.ConsumtionUnits
                };
            }).ToList();
        }

        public List<BiddingZoneState> MapToBusiness(List<ElectricalMarketDatapointStorageRecord> timeSeries)
        {
            return timeSeries.Select(r =>
            {
                return new BiddingZoneState
                {
                    PointOfTime = r.PointOfTime,
                    ProductionUnits = r.ProductionAmount,
                    ConsumtionUnits = r.ConsumptionAmount
                };
            }).ToList();
        }
    }
}
