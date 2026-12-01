using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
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

            var basePath = Directory.GetCurrentDirectory();
            var configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.Development.json", optional: true)
                .Build();

            var biddingZones = configuration.GetSection("Masterdata:biddingZones");

            if (biddingZones?.Value == null)
            {
                configuration = new ConfigurationBuilder()
                    .SetBasePath(basePath)
                    .AddJsonFile("appsettings.json")
                    .Build();

                biddingZones = configuration.GetSection("Masterdata:biddingZones");
            }

            if (biddingZones.Value == null) return;
            foreach (var bz in biddingZones.Value.Split(","))
            {
                Create(bz);
            }
        }

        public List<string> Entries()
        {
            return _memoryCache.Keys.Select(x => (string)x).ToList();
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
