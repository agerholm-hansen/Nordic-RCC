namespace NRCC.Storage.Models
{
    public class ElectricalMarketDatapointStorageRecord
    {
        public ElectricalMarketDatapointStorageRecord()
        {
            ExternalFlowList = new List<ElectricalMarketBiddingFlowStorageRecord>();
        }

        public DateTime PointOfTime { get; set; }
        public int ProductionAmount { get; set; }
        public int ConsumptionAmount { get; set; }
        public List<ElectricalMarketBiddingFlowStorageRecord> ExternalFlowList { get; set; }
    }
}
