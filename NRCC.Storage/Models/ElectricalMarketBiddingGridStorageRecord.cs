namespace NRCC.Storage.Models
{
    public class ElectricalMarketBiddingGridStorageRecord
    {
        public ElectricalMarketBiddingGridStorageRecord()
        {
            Timeseries = new List<ElectricalMarketDatapointStorageRecord>();
        }

        public required string BiddingGrid { get; set; }
        public List<ElectricalMarketDatapointStorageRecord> Timeseries { get; set; }
    }
}
