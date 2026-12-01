using FluentAssertions;
using NRCC.Storage;
using NRCC.Storage.Models;
using NRCC.Storage.Services;
using NSubstitute;

namespace nrcc.storage.test.Services.MemoryCaching
{
    public class ReadTests
    {
        [Test]
        public void Retrieving_on_an_unknown_bidding_zone_should_return_an_empty_list()
        {
            // arrange
            var memoryCacheMock = Substitute.For<IMemoryCacheWrapper>();
            memoryCacheMock.Get(Arg.Any<string>())
                .Returns((List<ElectricalMarketDatapointStorageRecord>?)null);
            var service = new MemoryStorageService(memoryCacheMock);

            // act
            var records = service.Read("TestA", new DateTime(2026, 11, 28, 12, 0, 0), new DateTime(2026, 11, 28, 15, 0, 0));

            // assert
            records.Should().HaveCount(0);
            memoryCacheMock.Received(1).Get(Arg.Is<string>(a => a == "TestA"));
        }

        [Test]
        public void Retriveing_should_only_return_records_fitting_the_filter()
        {
            // arrange
            var memoryCacheMock = Substitute.For<IMemoryCacheWrapper>();
            memoryCacheMock.Get(Arg.Any<string>())
                .Returns(new List<ElectricalMarketDatapointStorageRecord> {
                    new ElectricalMarketDatapointStorageRecord
                    {
                        PointOfTime = new DateTime(2026, 11, 28, 10, 0, 0)
                    },
                    new ElectricalMarketDatapointStorageRecord
                    {
                        PointOfTime = new DateTime(2026, 11, 28, 14, 0, 0)
                    },
                    new ElectricalMarketDatapointStorageRecord
                    {
                        PointOfTime = new DateTime(2026, 11, 28, 20, 0, 0)
                    }
                });
            var service = new MemoryStorageService(memoryCacheMock);

            // act
            var records = service.Read("TestA", new DateTime(2026, 11, 28, 12, 0, 0), new DateTime(2026, 11, 28, 15, 0, 0));

            // assert
            memoryCacheMock.Received(1).Get(Arg.Is<string>(a => a == "TestA"));
            records.Should().HaveCount(1);
            records.Should().Contain(c => c.PointOfTime == new DateTime(2026, 11, 28, 14, 0, 0));
        }
    }
}
