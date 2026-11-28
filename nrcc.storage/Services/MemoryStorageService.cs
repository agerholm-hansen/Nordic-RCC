
using System.Data;
using nrcc.storage.Models;

namespace nrcc.storage.Services
{
    public class MemoryStorageService : IMemoryStorageService
    {
        private readonly IMemoryCacheWrapper _memoryCache;

        public MemoryStorageService(IMemoryCacheWrapper memoryCache)
        {
            _memoryCache = memoryCache;
        }

        public bool TryCreate(string biddingGrid, List<ElectricalMarketDatapointStorageRecord> newTimeseriesList)
        {
            var existingTimeseries = _memoryCache.Get(biddingGrid);
            if (existingTimeseries != null)
            {
                return false;
            }

            _memoryCache.Create(biddingGrid);
            _memoryCache.Set(biddingGrid, newTimeseriesList);

            return true;
        }

        public List<ElectricalMarketDatapointStorageRecord> Read(string biddingGrid, DateTime fromTime, DateTime toTime)
        {
            var existingTimeseries = _memoryCache.Get(biddingGrid) ?? new List<ElectricalMarketDatapointStorageRecord>();

            return existingTimeseries
                .Where(datapoint => datapoint.PointOfTime >= fromTime && datapoint.PointOfTime <= toTime)
                .ToList();
        }

        public bool TryUpdate(string biddingGrid, List<ElectricalMarketDatapointStorageRecord> updatedTimeseriesList)
        {
            var existingTimeseries = _memoryCache.Get(biddingGrid);
            if (existingTimeseries == null)
            {
                return false;
            }
            existingTimeseries = UpdateExistingDatapoints(existingTimeseries, updatedTimeseriesList);
            existingTimeseries = AddNewDatapoints(existingTimeseries, updatedTimeseriesList);

            _memoryCache.Set(biddingGrid, existingTimeseries);

            return true;
        }


        public void Delete(string biddingGrid, DateTime fromTime, DateTime toTime)
        {
            var existingTimeseries = _memoryCache.Get(biddingGrid) ?? new List<ElectricalMarketDatapointStorageRecord>();

            var updatedTimeseries = existingTimeseries
                .Where(datapoint => datapoint.PointOfTime <= fromTime || datapoint.PointOfTime >= toTime)
                .ToList();

            _memoryCache.Set(biddingGrid, updatedTimeseries);
        }

        #region Helper methods

        /// <summary>
        /// Add new datapoints to existing timeseries
        /// </summary>
        /// <param name="updatedTimeseriesList">Timeseries containing (possible) updated datapoints</param>
        /// <param name="existingTimeseries">Current timeseries</param>
        private static List<ElectricalMarketDatapointStorageRecord> AddNewDatapoints(
            List<ElectricalMarketDatapointStorageRecord> existingTimeseries,
            List<ElectricalMarketDatapointStorageRecord> updatedTimeseriesList)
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
            List<ElectricalMarketDatapointStorageRecord> existingTimeseries,
            List<ElectricalMarketDatapointStorageRecord> updatedTimeseriesList)
        {
            return existingTimeseries
                .Where(et => updatedTimeseriesList.Any(ut => et.PointOfTime == ut.PointOfTime))
                .Select(et => updatedTimeseriesList.First(et => et.PointOfTime == et.PointOfTime))
                .ToList();
        }

        #endregion Helper methods
    }
}
