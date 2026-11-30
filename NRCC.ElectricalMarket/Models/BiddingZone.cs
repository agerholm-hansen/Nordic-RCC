namespace NRCC.ElectricalMarket.Models
{
    /// <summary>
    /// Single time zone with its timeeries
    /// </summary>
    public class BiddingZone
    {
        public BiddingZone()
        {
            StateList = new List<BiddingZoneState>();
        }

        public List<BiddingZoneState> StateList { get; set; }
    }
}
