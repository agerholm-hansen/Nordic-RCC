using NRCC.Storage.Models;
using NRCC.ElectricalMarket.Models;

namespace NRCC.Main.Mappers
{
    public class BiddingZoneStateMapper : IBiddingZoneStateMapper
    {
        public List<ElectricalMarketDatapointStorageRecord> MapToStorage(List<BiddingZoneSource> timeSeries)
        {
            return timeSeries.Select(x => MapToStorage(x)).ToList();
        }

        public ElectricalMarketDatapointStorageRecord MapToStorage(BiddingZoneSource datapoint)
        {
            return new ElectricalMarketDatapointStorageRecord
            {
                PointOfTime = datapoint.PointOfTime,
                ProductionAmount = datapoint.ProductionUnits,
                ConsumptionAmount = datapoint.ConsumptionUnits,
                ExternalFlowList = datapoint.FlowList.Select(f => MapFlowToStorage(f)).ToList()
            };
        }

        private ElectricalMarketBiddingFlowStorageRecord MapFlowToStorage(BiddingZoneFlowDatapoint f)
        {
            return new ElectricalMarketBiddingFlowStorageRecord
            {
                BiddingZone = f.ExternalBiddingZone,
                Amount = f.UnitAmount
            };
        }

        public List<BiddingZoneSource> MapToBusiness(List<ElectricalMarketDatapointStorageRecord> timeSeries)
        {
            return timeSeries.Select(r => MapToBusiness(r)).ToList();
        }

        public BiddingZoneSource MapToBusiness(ElectricalMarketDatapointStorageRecord datapoint)
        {
            return new BiddingZoneSource
            {
                PointOfTime = datapoint.PointOfTime,
                ProductionUnits = datapoint.ProductionAmount,
                ConsumptionUnits = datapoint.ConsumptionAmount,
                FlowList = datapoint.ExternalFlowList.Select(f => MapFlowToBusiness(f)).ToList()
            };
        }

        private BiddingZoneFlowDatapoint MapFlowToBusiness(ElectricalMarketBiddingFlowStorageRecord f)
        {
            return new BiddingZoneFlowDatapoint
            {
                ExternalBiddingZone = f.BiddingZone,
                UnitAmount = f.Amount
            };
        }
    }
}
