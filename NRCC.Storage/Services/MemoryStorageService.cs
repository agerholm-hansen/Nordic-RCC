
using System.Data;
using NRCC.Storage.Models;

namespace NRCC.Storage.Services
{
    public class MemoryStorageService : IMemoryStorageService
    {
        private readonly IMemoryCacheWrapper _memoryCache;

        public MemoryStorageService(IMemoryCacheWrapper memoryCache)
        {
            _memoryCache = memoryCache;
        }

        public List<string> BiddingZoneMasterdata()
        {
            return _memoryCache.BiddingZoneEntries();
        }

        public bool TryCreate(string biddingGrid, List<ElectricalMarketDatapointStorageRecord> newTimeseriesList)
        {
            if (_memoryCache.Contains(biddingGrid))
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

            existingTimeseries = existingTimeseries
                .Where(existingDatapoint => DataPointFound(updatedTimeseriesList, existingDatapoint) == false)
                .Concat(updatedTimeseriesList)
                .ToList();

            _memoryCache.Set(biddingGrid, existingTimeseries);

            return true;
        }

        public void Delete(string biddingGrid, DateTime fromTime, DateTime toTime)
        {
            var existingTimeseries = _memoryCache.Get(biddingGrid) ?? new List<ElectricalMarketDatapointStorageRecord>();

            var updatedTimeseries = existingTimeseries
                .Where(datapoint => datapoint.PointOfTime < fromTime || datapoint.PointOfTime > toTime)
                .ToList();

            _memoryCache.Set(biddingGrid, updatedTimeseries);
        }

        #region Helpers

        private static bool DataPointFound(List<ElectricalMarketDatapointStorageRecord> timeseries, ElectricalMarketDatapointStorageRecord datapoint)
        {
            return timeseries.Any(et => et.PointOfTime == datapoint.PointOfTime);
        }

        #endregion Helpers
    }
}
