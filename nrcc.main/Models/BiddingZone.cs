namespace nrcc.main.Models
{
    /// <summary>
    /// Single time zone with its timeeries
    /// </summary>
    public class BiddingZone
    {
        public BiddingZone()
        {
            TimeSeriesDataList = new List<BiddingZoneState>();
        }

        public BiddingZoneEnum Name { get; set; }
        public List<BiddingZoneState> TimeSeriesDataList { get; set; }
    }
}
