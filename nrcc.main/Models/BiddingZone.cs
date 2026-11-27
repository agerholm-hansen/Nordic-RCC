namespace nrcc.main.Models
{
    /// <summary>
    /// Single time zone with its timeeries
    /// </summary>
    public class BiddingZone
    {
        public BiddingZone()
        {
            TimeSeriesDataList = new ElectricityMarketDataPoint();
        }

        public required string Name { get; set; }
        public ElectricityMarketDataPoint TimeSeriesDataList { get; set; }
    }
}
