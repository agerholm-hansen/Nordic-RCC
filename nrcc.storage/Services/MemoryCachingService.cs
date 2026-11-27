using System.Runtime.Caching;
using nrcc.storage.Models;

namespace nrcc.storage.Services
{
    public interface IMemoryCachingService : IDisposable
    {

    }

    public class MemoryCachingService : IMemoryCachingService
    {
        private MemoryCache _storageCache;

        public MemoryCachingService(MemoryCache storageCache)
        {
            _storageCache = storageCache;
        }

        public void Create(string biddingGrid, List<ElectricalMarketDatapointStorageRecord> timeseriesList)
        {
            var timeseries = _storageCache.Get(biddingGrid);

        }

        public List<ElectricalMarketDatapointStorageRecord> Read(string biddingGrid, DateTime fromTime, DateTime toTime)
        {
            return new List<ElectricalMarketDatapointStorageRecord>();
        }

        public void Updated(string biddingGrid, List<ElectricalMarketDatapointStorageRecord> timeseriesList)
        {

        }

        public void Delete(string biddingGrid, DateTime fromTime, DateTime toTime)
        {

        }

        public void Dispose()
        {
            if (_storageCache != null)
            {
                _storageCache.Dispose();
            }
        }
    }
}
