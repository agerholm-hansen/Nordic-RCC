namespace NRCC.ElectricalMarket.Models
{
    /// <summary>
    /// Flow bidding
    /// </summary>
    public class BiddingZoneFlowDatapoint
    {
        /// <summary>
        /// External other BiddingZone
        /// </summary>
        public required string ExternalBiddingZone { get; set; }

        /// <summary>
        /// Positive amount denotes an import (external production) that is made available for local consumption
        /// Negative amount denotes an export that is removed from production and thus not available for local consumption
        /// </summary>
        public int UnitAmount { get; set; }
    }
}
