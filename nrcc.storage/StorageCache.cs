using System.Runtime.Caching;

namespace nrcc.storage
{
    public interface IStorageCache
    {

    }

    public class StorageCache : IStorageCache
    {
        private readonly MemoryCache _memoryCache;

        public StorageCache(MemoryCache memoryCache)
        {
            _memoryCache = new MemoryCache("ElectricirtyMarket");
        }

        public void Create()
        {

        }
    }
}
