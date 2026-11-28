using nrcc.storage.Models;

namespace nrcc.storage
{
    /// <summary>
    /// The interface for MemoryCache does not include all concrete methods (e.g. 'set' method especially).
    /// This wrapper is ment as an custom extented and type-strong contract as well as something mockable for testing.
    /// </summary>
    public interface IMemoryCacheWrapper
    {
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

        void Set(string biddingZone, List<ElectricalMarketDatapointStorageRecord> timeseries);
    }
}
