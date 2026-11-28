namespace nrcc.storage.Models
{
    public class ElectricalMarketDatapointStorageRecord
    {
        public ElectricalMarketDatapointStorageRecord()
        {
            ExternalFlowList = new List<ElectricalMarketBiddingFlowStorageRecord>();
        }

        public DateTime PointOfTime { get; set; }
        public decimal ProductionAmount { get; set; }
        public decimal ConsumtionAmount { get; set; }
        public List<ElectricalMarketBiddingFlowStorageRecord> ExternalFlowList { get; set; }
    }
}
