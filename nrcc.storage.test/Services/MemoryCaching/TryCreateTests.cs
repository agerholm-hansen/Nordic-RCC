using Microsoft.Extensions.Caching.Memory;
using nrcc.storage.Models;
using nrcc.storage.Services;

namespace nrcc.storage.test.Services.MemoryCaching
{
    public class TryCreateTests
    {
        [Test]
        [Category("Integration")]
        public void Creating_a_new_bidding_zone_with_empty_list_should_not_break()
        {
            // arrange

            var service = new MemoryCachingService(new MemoryCache(new MemoryCacheOptions()));

            // act
            service.TryCreate("TestA", new List<ElectricalMarketDatapointStorageRecord>());

            // assert
            service.Read("TestA", new DateTime(2026, 11, 28, 12, 0, 0), new DateTime(2026, 11, 28, 12, 0, 0));
        }
    }
}
