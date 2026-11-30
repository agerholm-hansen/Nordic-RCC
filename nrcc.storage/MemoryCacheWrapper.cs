using Microsoft.Extensions.Caching.Memory;
using nrcc.storage.Models;

namespace nrcc.storage
{
    /// <summary>
    /// <inheritdoc />
    /// </summary>
    public class MemoryCacheWrapper : IMemoryCacheWrapper, IDisposable
    {
        private readonly MemoryCache _memoryCache;

        public MemoryCacheWrapper()
        {
            _memoryCache = new MemoryCache(new MemoryCacheOptions());
        }

        public void Create(string biddingZone)
        {
            _memoryCache.CreateEntry(biddingZone);
        }

        public List<ElectricalMarketDatapointStorageRecord>? Get(string biddingZone)
        {
            return _memoryCache.TryGetValue<List<ElectricalMarketDatapointStorageRecord>?>(biddingZone, out var records) ? records : null;
        }

        public bool Contains(string biddingZone)
        {
            return Get(biddingZone) != null;
        }

        public void Set(string biddingZone, List<ElectricalMarketDatapointStorageRecord> timeseries)
        {
            _memoryCache.Set(biddingZone, timeseries);
        }

        public void Dispose()
        {
            if (_memoryCache != null)
            {
                _memoryCache.Dispose();
            }
        }
    }
}
