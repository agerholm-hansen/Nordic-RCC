namespace nrcc.main.Models
{
    /// <summary>
    /// Flow bidding
    /// </summary>
    public class ElectrivityMarketExternalFlow
    {
        /// <summary>
        /// External other BiddingZone
        /// </summary>
        public required string BiddingZone { get; set; }

        /// <summary>
        /// Positive amount denotes an import (external production) that is made available for local consumption
        /// Negatiuve amount denotes an export that is removed from production and thus not available for local consumption
        /// </summary>
        public decimal Amount { get; set; }
    }
}
