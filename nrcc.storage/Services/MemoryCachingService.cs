
using System.Data;
using Microsoft.Extensions.Caching.Memory;
using nrcc.storage.Models;

namespace nrcc.storage.Services
{
    public class MemoryCachingService : IMemoryCachingService
    {
        private readonly IMemoryCache _storageCache;

        public MemoryCachingService(IMemoryCache storageCache)
        {
            _storageCache = storageCache;
        }

        public bool TryCreate(string biddingGrid, List<ElectricalMarketDatapointStorageRecord> newTimeseriesList)
        {
            var existingTimeseries = Lookup(biddingGrid);
            if (existingTimeseries != null)
            {
                return false;
            }

            _storageCache.CreateEntry(biddingGrid);
            _storageCache.Set(biddingGrid, newTimeseriesList);

            return true;
        }

        public List<ElectricalMarketDatapointStorageRecord> Read(string biddingGrid, DateTime fromTime, DateTime toTime)
        {
            var existingTimeseries = Lookup(biddingGrid) ?? new List<ElectricalMarketDatapointStorageRecord>();

            return existingTimeseries
                .Where(datapoint => datapoint.PointOfTime >= fromTime && datapoint.PointOfTime <= toTime)
                .ToList();
        }

        public bool TryUpdate(string biddingGrid, List<ElectricalMarketDatapointStorageRecord> updatedTimeseriesList)
        {
            var existingTimeseries = Lookup(biddingGrid);
            if (existingTimeseries == null)
            {
                return false;
            }
            existingTimeseries = UpdateExistingDatapoints(updatedTimeseriesList, existingTimeseries);
            existingTimeseries = AddNewDatapoints(updatedTimeseriesList, existingTimeseries);

            _storageCache.Set(biddingGrid, existingTimeseries);

            return true;
        }


        public void Delete(string biddingGrid, DateTime fromTime, DateTime toTime)
        {
            var existingTimeseries = Lookup(biddingGrid) ?? new List<ElectricalMarketDatapointStorageRecord>();

            var updatedTimeseries = existingTimeseries
                .Where(datapoint => datapoint.PointOfTime <= fromTime || datapoint.PointOfTime >= toTime)
                .ToList();

            _storageCache.Set(biddingGrid, updatedTimeseries);
        }

        #region Helper methods

        /// <summary>
        /// Try getting timeseries for a Bidding zone in the memory cache
        /// </summary>
        /// <param name="biddingZone">Name of bidding zone</param>
        private List<ElectricalMarketDatapointStorageRecord>? Lookup(string biddingZone)
        {
            _ = _storageCache.TryGetValue<List<ElectricalMarketDatapointStorageRecord>>(biddingZone, out var existingTimeseries);

            return existingTimeseries;
        }

        /// <summary>
        /// Add new datapoints to existing timeseries
        /// </summary>
        /// <param name="updatedTimeseriesList">Timeseries containing (possible) updated datapoints</param>
        /// <param name="existingTimeseries">Current timeseries</param>
        private List<ElectricalMarketDatapointStorageRecord> AddNewDatapoints(
            List<ElectricalMarketDatapointStorageRecord> updatedTimeseriesList,
            List<ElectricalMarketDatapointStorageRecord> existingTimeseries)
        {
            return existingTimeseries.Concat(updatedTimeseriesList
                .Where(ut => existingTimeseries.Any(ut => ut.PointOfTime == ut.PointOfTime) == false))
                .ToList();
        }

        /// <summary>
        /// Find and updated existing datapoints based on updated timeseries
        /// </summary>
        /// <param name="updatedTimeseriesList">Timeseries containing (possible) updated datapoints</param>
        /// <param name="existingTimeseries">Current timeseries</param>
        private List<ElectricalMarketDatapointStorageRecord> UpdateExistingDatapoints(
            List<ElectricalMarketDatapointStorageRecord> updatedTimeseriesList,
            List<ElectricalMarketDatapointStorageRecord> existingTimeseries)
        {
            return existingTimeseries
                .Where(et => updatedTimeseriesList.Any(ut => et.PointOfTime == ut.PointOfTime))
                .Select(et => et = TryGetUpdateDatapoint(updatedTimeseriesList, et))
                .ToList();
        }

        /// <summary>
        /// Try to get datapoint from the updated timeseries.
        /// </summary>
        /// <param name="updatedTimeseriesList">Timeseries containing (possible) updated datapoints</param>
        /// <param name="existingTimeseries">Current timeseries</param>
        /// <exception cref="Exception">This should not happen thanks to the initial filter but added for safety.</exception>
        private ElectricalMarketDatapointStorageRecord TryGetUpdateDatapoint(
            List<ElectricalMarketDatapointStorageRecord> updatedTimeseriesList,
            ElectricalMarketDatapointStorageRecord existingDataPoint)
        {
            var datapoint = updatedTimeseriesList
                .FirstOrDefault(et => et.PointOfTime == existingDataPoint.PointOfTime);

            if (datapoint == null)
            {
                throw new Exception("General error!! EC-01: Updating BiddingZone timeseries failed!");
            }

            return datapoint;
        }

        #endregion Helper methods
    }
}
