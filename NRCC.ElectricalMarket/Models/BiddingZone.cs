namespace NRCC.ElectricalMarket.Models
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

        public List<BiddingZoneState> TimeSeriesDataList { get; set; }
    }
}
