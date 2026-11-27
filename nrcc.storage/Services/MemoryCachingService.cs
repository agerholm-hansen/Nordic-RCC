using System.Collections;

namespace nrcc.storage.Services
{
    public class MemoryCachingService
    {
        public void Create(string biddingGrid, List<ElectricalMarketDatapointStorageRecord> timeseriesList)
        {

        }

        public List<ElectricalMarketDatapointStorageRecord> Read(string biddingGrid, DateTime fromTime, DateTime toTime)
        {
            return new List<ElectricalMarketDatapointStorageRecord>();
        }

        public void Updated(string biddingGrid, List<ElectricalMarketDatapointStorageRecord> timeseriesList)
        {

        }

        public void Delete(string biddingGrid, DateTime fromTime, DateTime toTime)
        {

        }
    }


    public class ElectricalMarketBiddingGridStorageRecord
    {
        public ElectricalMarketBiddingGridStorageRecord()
        {
            Timeseries = new Hashtable();
        }

        public required string BiddingGrid { get; set; }
        public Hashtable Timeseries { get; set; }
    }

    public class ElectricalMarketDatapointStorageRecord
    {
        public DateTime Time { get; set; }
        public decimal MarketValue { get; set; }
    }
}
