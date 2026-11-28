using Microsoft.Extensions.Caching.Memory;
using nrcc.storage.Models;

namespace nrcc.storage
{
    /// <summary>
    /// <inheritdoc />
    /// </summary>
    public class MemoryCacheWrapper : IMemoryCacheWrapper
    {
        private readonly IMemoryCache _memoryCache;

        public MemoryCacheWrapper(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }

        public void Create(string biddingZone)
        {
            _memoryCache.CreateEntry(biddingZone);
        }

        public List<ElectricalMarketDatapointStorageRecord>? Get(string biddingZone)
        {
            return _memoryCache.Get<List<ElectricalMarketDatapointStorageRecord>?>(biddingZone);
        }

        public void Set(string biddingZone, List<ElectricalMarketDatapointStorageRecord> timeseries)
        {
            _memoryCache.Set(biddingZone, timeseries);
        }
    }
}
