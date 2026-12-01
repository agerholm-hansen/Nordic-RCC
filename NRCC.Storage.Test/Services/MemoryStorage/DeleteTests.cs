using NRCC.Storage;
using NRCC.Storage.Models;
using NRCC.Storage.Services;
using NSubstitute;

namespace nrcc.storage.test.Services.MemoryCaching
{
    public class DeleteTests
    {
        [Test]
        public void Delete_on_an_unknown_bidding_zone_should_not_fail_and_return_successfully()
        {
            // arrange
            var memoryCacheMock = Substitute.For<IMemoryCacheWrapper>();
            memoryCacheMock.Get(Arg.Any<string>())
                .Returns((List<ElectricalMarketDatapointStorageRecord>?)null);
            var service = new MemoryStorageService(memoryCacheMock);

            // act
            service.Delete("TestD", new DateTime(2026, 11, 28, 12, 0, 0), new DateTime(2026, 11, 28, 15, 0, 0));

            // assert
            memoryCacheMock.Received(1).Get(Arg.Is<string>(a => a == "TestD"));
            memoryCacheMock.Received(1).Set(Arg.Is<string>(a => a == "TestD"), Arg.Any<List<ElectricalMarketDatapointStorageRecord>>());
        }

        [Test]
        public void Delete_with_filter_that_does_not_match_any_records_within_filter_should_succeed()
        {
            // arrange
            var memoryCacheMock = Substitute.For<IMemoryCacheWrapper>();
            memoryCacheMock.Get(Arg.Any<string>())
                .Returns(new List<ElectricalMarketDatapointStorageRecord>
                {
                    new ElectricalMarketDatapointStorageRecord
                    {
                        PointOfTime = new DateTime(2026,11,28,15,0,0)
                    }
                });
            var service = new MemoryStorageService(memoryCacheMock);

            // act
            service.Delete("TestD", new DateTime(2026, 11, 28, 18, 0, 0), new DateTime(2026, 11, 28, 20, 0, 0));

            // assert
            memoryCacheMock.Received(1).Get(Arg.Is<string>(a => a == "TestD"));
            memoryCacheMock.Received(1).Set(Arg.Is<string>(a => a == "TestD"), Arg.Is<List<ElectricalMarketDatapointStorageRecord>>(a =>
                a.Count == 1 && a.FirstOrDefault(x => x.PointOfTime == new DateTime(2026, 11, 28, 15, 0, 0)) != null)
            );
        }

        [Test]
        public void Delete_should_only_remove_datapoints_within_filter()
        {
            // arrange
            var memoryCacheMock = Substitute.For<IMemoryCacheWrapper>();
            memoryCacheMock.Get(Arg.Any<string>())
                .Returns(new List<ElectricalMarketDatapointStorageRecord>
                {
                    new ElectricalMarketDatapointStorageRecord
                    {
                        PointOfTime = new DateTime(2026,11,28,9,0,0)
                    },
                    new ElectricalMarketDatapointStorageRecord
                    {
                        PointOfTime = new DateTime(2026,11,28,15,0,0)
                    }
                });
            var service = new MemoryStorageService(memoryCacheMock);

            // act
            service.Delete("TestD", new DateTime(2026, 11, 28, 12, 0, 0), new DateTime(2026, 11, 28, 23, 0, 0));

            // assert
            memoryCacheMock.Received(1).Get(Arg.Is<string>(a => a == "TestD"));
            memoryCacheMock.Received(1).Set(Arg.Is<string>(a => a == "TestD"), Arg.Is<List<ElectricalMarketDatapointStorageRecord>>(a =>
                a.Count == 1 && a.FirstOrDefault(x => x.PointOfTime == new DateTime(2026, 11, 28, 9, 0, 0)) != null)
            );
        }
    }
}
