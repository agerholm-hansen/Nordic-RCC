using NRCC.Storage.Models;

namespace NRCC.Storage.Services
{
    public interface IMemoryStorageService
    {
        /// <summary>
        /// List of bidding zones in masterdata
        /// </summary>
        /// <returns></returns>
        List<string> BiddingZoneMasterdata();

        /// <summary>
        /// Delete datapoints with a timespan for a bidding zone 
        /// </summary>
        /// <param name="biddingGrid">String representing the name of the Bidding grid</param>
        /// <param name="fromTime">Initial time for the timeseries</param>
        /// <param name="toTime">Final time for the timeseries</param>
        /// <returns></returns>
        void Delete(string biddingGrid, DateTime fromTime, DateTime toTime);

        /// <summary>
        /// Retrieve datapoints with a timespan for a bidding zone 
        /// </summary>
        /// <param name="biddingGrid">String representing the name of the Bidding grid</param>
        /// <param name="fromTime">Initial time for the timeseries</param>
        /// <param name="toTime">Final time for the timeseries</param>
        /// <returns>Timeseries for the bidding zone</returns>
        List<ElectricalMarketDatapointStorageRecord> Read(string biddingGrid, DateTime fromTime, DateTime toTime);

        /// <summary>
        /// Try to create a new timeseries for the specified Bidding grid.
        /// This will fail if the Bidding grid already exits.
        /// </summary>
        /// <param name="biddingGrid">String representing the name of the Bidding grid</param>
        /// <param name="newTimeseriesList">List of timeseries datapoints</param>
        /// <returns>
        ///   <list type="table">
        ///     <item>
        ///       <term>True</term>
        ///       <description>BiddingGrid was create</description>.
        ///     </item>
        ///     <item>
        ///       <term>False</term>
        ///       <description>BiddingGrid was NOT create since it already exists.</description>
        ///     </item>
        ///   </list>
        /// </returns>
        bool TryCreate(string biddingGrid, List<ElectricalMarketDatapointStorageRecord> newTimeseriesList);

        /// <summary>
        /// Try to update an existing timeseries for the specified Bidding grid.
        /// This will fail if the Bidding grid does NOT already exit.
        /// </summary>
        /// <param name="biddingGrid">String representing the name of the Bidding grid</param>
        /// <param name="newTimeseriesList">List of timeseries datapoints</param>
        /// <returns>
        ///   <list type="table">
        ///     <item>
        ///       <term>True</term>
        ///       <description>BiddingGrid was updated</description>.
        ///     </item>
        ///     <item>
        ///       <term>False</term>
        ///       <description>BiddingGrid was NOT updated since it does NOT exist.</description>
        ///     </item>
        ///   </list>
        /// </returns>
        bool TryUpdate(string biddingGrid, List<ElectricalMarketDatapointStorageRecord> newTimeseriesList);
    }
}
