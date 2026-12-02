using FluentAssertions;
using NRCC.Storage;
using NRCC.Storage.Models;
using NRCC.Storage.Services;
using NSubstitute;

namespace nrcc.storage.test.Services.MemoryCaching
{
    public class TryUpdateTests
    {
        [Test]
        public void Update_on_an_unknown_bidding_zone_should_return_a_failure()
        {
            // arrange
            var memoryCacheMock = Substitute.For<IMemoryCacheWrapper>();
            memoryCacheMock.BiddingZoneEntries()
                .Returns(new List<string> { "KnownZone" });
            memoryCacheMock.Get(Arg.Any<string>())
                .Returns((List<ElectricalMarketDatapointStorageRecord>?)null);
            var service = new MemoryStorageService(memoryCacheMock);

            // act
            var state = service.TryUpdate("TestC", new List<ElectricalMarketDatapointStorageRecord>
            {
                new ElectricalMarketDatapointStorageRecord
                {
                    PointOfTime = new DateTime(2026,11,28,13,0,0),
                    ProductionAmount = 12,
                    ConsumptionAmount = 10
                }
            });

            // assert
            state.Should().BeFalse();
            memoryCacheMock.Received(1).Get(Arg.Is<string>(a => a == "TestC"));
            memoryCacheMock.Received(0).Set(Arg.Is<string>(a => a == "TestC"), Arg.Any<List<ElectricalMarketDatapointStorageRecord>>());
        }

        [Test]
        public void Update_on_a_bidding_zone_should_update_the_datapoint()
        {
            // arrange
            var memoryCacheMock = Substitute.For<IMemoryCacheWrapper>();
            memoryCacheMock.BiddingZoneEntries()
                .Returns(new List<string> { "TestC" });
            memoryCacheMock.Get(Arg.Any<string>())
                .Returns(new List<ElectricalMarketDatapointStorageRecord>
                {
                    new ElectricalMarketDatapointStorageRecord
                    {
                        PointOfTime = new DateTime(2026,11,28,13,0,0),
                        ProductionAmount = 12,
                        ConsumptionAmount = 10
                    }
                });
            var service = new MemoryStorageService(memoryCacheMock);

            // act
            var state = service.TryUpdate("TestC", new List<ElectricalMarketDatapointStorageRecord>
            {
                new ElectricalMarketDatapointStorageRecord
                {
                    PointOfTime = new DateTime(2026,11,28,13,0,0),
                    ProductionAmount = 14,
                    ConsumptionAmount = 11
                }
            });

            // assert
            state.Should().BeTrue();
            memoryCacheMock.Received(1).Get(Arg.Is<string>(a => a == "TestC"));
            memoryCacheMock.Received(1).Set(Arg.Is<string>(a => a == "TestC"), Arg.Is<List<ElectricalMarketDatapointStorageRecord>>(a =>
                a.Count == 1
                    && a.FirstOrDefault(x => x.PointOfTime == new DateTime(2026, 11, 28, 13, 0, 0) && x.ProductionAmount == 14 && x.ConsumptionAmount == 11) != null
            ));
        }

        [Test]
        public void Update_on_a_bidding_zone_should_add_new_datapoints_to_existing_timeseries()
        {
            // arrange
            var memoryCacheMock = Substitute.For<IMemoryCacheWrapper>();
            memoryCacheMock.BiddingZoneEntries()
                .Returns(new List<string> { "TestC" });
            memoryCacheMock.Get(Arg.Any<string>())
                .Returns(new List<ElectricalMarketDatapointStorageRecord>
                {
                    new ElectricalMarketDatapointStorageRecord
                    {
                        PointOfTime = new DateTime(2026,11,28,13,0,0),
                        ProductionAmount = 12,
                        ConsumptionAmount = 10
                    }
                });
            var service = new MemoryStorageService(memoryCacheMock);

            // act
            var state = service.TryUpdate("TestC", new List<ElectricalMarketDatapointStorageRecord>
            {
                new ElectricalMarketDatapointStorageRecord
                {
                    PointOfTime = new DateTime(2026,11,28,14,0,0),
                    ProductionAmount = 14,
                    ConsumptionAmount = 11
                }
            });

            // assert
            state.Should().BeTrue();
            memoryCacheMock.Received(1).Get(Arg.Is<string>(a => a == "TestC"));
            memoryCacheMock.Received(1).Set(Arg.Is<string>(a => a == "TestC"), Arg.Is<List<ElectricalMarketDatapointStorageRecord>>(a => a.Count == 2
                && a.FirstOrDefault(x => x.PointOfTime == new DateTime(2026, 11, 28, 13, 0, 0) && x.ProductionAmount == 12 && x.ConsumptionAmount == 10) != null
                && a.FirstOrDefault(x => x.PointOfTime == new DateTime(2026, 11, 28, 14, 0, 0) && x.ProductionAmount == 14 && x.ConsumptionAmount == 11) != null
            ));
        }
    }
}
