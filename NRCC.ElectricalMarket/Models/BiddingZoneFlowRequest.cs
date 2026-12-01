namespace NRCC.ElectricalMarket.Models
{
    /// <summary>
    /// Flow bidding
    /// </summary>
    public class BiddingZoneFlowRequest
    {
        public DateTime PointOfTime { get; set; }
        public required string SourceBiddingZone { get; set; }
        public int UnitAmount { get; set; }
    }
}
