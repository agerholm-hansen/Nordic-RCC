using Microsoft.Extensions.Caching.Memory;
using NRCC.Storage.Models;
using NRCC.Storage.Services;

namespace NRCC.Storage
{
    /// <summary>
    /// <inheritdoc />
    /// </summary>
    public class MemoryCacheWrapper : IMemoryCacheWrapper, IDisposable
    {
        private readonly MemoryCache _memoryCache;
        private MasterdataConfig _masterdata;

        public MemoryCacheWrapper(IMasterdataService masterdataService)
        {
            _memoryCache = new MemoryCache(new MemoryCacheOptions());

            var masterdata = masterdataService.GetMasterdata();

            if (masterdata == null) throw new Exception("Masterdata from configuration not found!");
            foreach (var bz in masterdata.BiddingZones)
            {
                Create(bz);
            }

            // Hack. issue with some memory caching functionality
            _masterdata = new MasterdataConfig
            {
                BiddingZones = masterdata.BiddingZones
            };
        }

        public List<string> BiddingZoneEntries()
        {
            // return _memoryCache.Keys.Select(x => (string)x).ToList();        // Todo: Debug this. Always returns empty
            return _masterdata.BiddingZones;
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
