using FluentAssertions;
using NRCC.Storage;
using NRCC.Storage.Models;
using NRCC.Storage.Services;
using NSubstitute;

namespace nrcc.storage.test.Services.MemoryCaching
{
    /// <summary>
    /// These tests are to ensure that the third party IMemoryCache is set up and used correctly
    /// </summary>
    public class IntegrationTests
    {
        [Test]
        [Category("Integration")]
        public void Creating_and_reading_to_the_memory_cache_successfully_will_cover_basic_set_and_get_functionality()
        {
            // arrange
            var masterdataMock = Substitute.For<IMasterdataService>();
            masterdataMock.GetMasterdata().Returns(new MasterdataConfig());
            var service = new MemoryStorageService(new MemoryCacheWrapper(masterdataMock));

            // act
            service.TryCreate("TestA", new List<ElectricalMarketDatapointStorageRecord>
            {
                new ElectricalMarketDatapointStorageRecord
                {
                    PointOfTime = new DateTime(2026,11,28,12,0,0),
                    ProductionAmount = 2,
                    ConsumptionAmount = 1
                },
                new ElectricalMarketDatapointStorageRecord
                {
                    PointOfTime = new DateTime(2026,11,28,12,1,0),
                    ProductionAmount = 4,
                    ConsumptionAmount = 2
                }
            });
            var stored = service.Read("TestA", new DateTime(2026, 11, 28, 12, 0, 0), new DateTime(2026, 11, 28, 12, 1, 0));

            // assert
            stored.Should().NotBeNull();
            stored.Should().HaveCount(2);
            stored.Should().Contain(x => x.PointOfTime == new DateTime(2026, 11, 28, 12, 0, 0) && x.ProductionAmount == 2 && x.ConsumptionAmount == 1);
            stored.Should().Contain(x => x.PointOfTime == new DateTime(2026, 11, 28, 12, 1, 0) && x.ProductionAmount == 4 && x.ConsumptionAmount == 2);
        }
    }
}
