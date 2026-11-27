namespace nrcc.storage.Models
{
    public class ElectricalMarketBiddingGridStorageRecord
    {
        public ElectricalMarketBiddingGridStorageRecord()
        {
            Timeseries = new List<ElectricalMarketBiddingFlowStorageRecord>();
        }

        public required string BiddingGrid { get; set; }
        public List<ElectricalMarketBiddingFlowStorageRecord> Timeseries { get; set; }
    }
}
