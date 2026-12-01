using NRCC.Storage.Models;

namespace NRCC.Storage
{
    /// <summary>
    /// The interface for MemoryCache does not include all concrete methods (e.g. 'set' method especially).
    /// This wrapper is ment as an custom extented and type-strong contract as well as something mockable for testing.
    /// </summary>
    public interface IMemoryCacheWrapper
    {
        /// <summary>
        /// Return list on bidding zones
        /// </summary>
        /// <returns></returns>
        List<string> BiddingZoneEntries();

        /// <summary>
        /// Create empty record for specified bidding zone.
        /// </summary>
        /// <param name="biddingZone">Name of bidding zone</param>
        void Create(string biddingZone);

        /// <summary>
        /// Retrieve timeseries based on bidding zone.
        /// </summary>
        /// <param name="biddingZone">Name of bidding zone</param>
        /// <returns>
        ///   Special states:-
        ///   <list type="table">
        ///     <item>
        ///       <term>Null</term>
        ///       <description>Bidding zone does not exists.</description>.
        ///     </item>
        ///     <item>
        ///       <term>Empty list</term>
        ///       <description>Bidding zone exists but does not contain any timeseries data.</description>.
        ///     </item>
        ///   </list>
        /// </returns>
        List<ElectricalMarketDatapointStorageRecord>? Get(string biddingZone);

        /// <summary>
        /// Check if bidding zone already exists
        /// </summary>
        /// <param name="biddingZone">Name of bidding zone</param>
        /// <returns>True if bidding zone exists</returns>
        bool Contains(string biddingZone);

        /// <summary>
        /// Set the full timeseries for the bidding zone. 
        /// The new timeseries will replace the existing one completely.
        /// </summary>
        /// <param name="biddingZone">Name of the bidding zone</param>
        /// <param name="timeseries">The new replacement timeseries</param>
        void Set(string biddingZone, List<ElectricalMarketDatapointStorageRecord> timeseries);
    }
}
