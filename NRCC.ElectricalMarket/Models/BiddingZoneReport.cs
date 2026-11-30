namespace NRCC.ElectricalMarket.Models
{
    /// <summary>
    /// Full report for bidding zone including timeeries for flow and availabel units
    /// </summary>
    public class BiddingZoneReport : BiddingZone
    {
        public BiddingZoneReport()
        {
            ExternalFlowList = new List<BiddingZoneFlow>();
        }

        public List<BiddingZoneFlow> ExternalFlowList { get; set; }

        /// <summary>
        /// Left over unit(s) from consumption and flow
        /// </summary>
        public int AvailableUnits { get; set; }
    }
}
