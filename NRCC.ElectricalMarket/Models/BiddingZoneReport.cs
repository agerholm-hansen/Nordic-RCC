namespace NRCC.ElectricalMarket.Models
{
    /// <summary>
    /// Full report for bidding zone including timeeries for flow and availabel units
    /// </summary>
    public class BiddingZoneReport
    {
        public BiddingZoneReport()
        {
            ExternalFlowList = new List<BiddingZoneFlowDatapoint>();
        }

        public List<BiddingZoneFlowDatapoint> ExternalFlowList { get; set; }
    }
}
