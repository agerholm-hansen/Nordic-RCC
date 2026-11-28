using FluentAssertions;
using nrcc.storage.Models;
using nrcc.storage.Services;
using NSubstitute;

namespace nrcc.storage.test.Services.MemoryCaching
{
    public class CreateTests
    {
        [Test]
        public void Creating_with_an_empty_list_should_be_successfull_and_return_true_to_indicate_this()
        {
            // arrange
            var memoryCacheMock = Substitute.For<IMemoryCacheWrapper>();
            memoryCacheMock.Get(Arg.Any<string>())
                .Returns((List<ElectricalMarketDatapointStorageRecord>?)null);
            memoryCacheMock.Create(Arg.Any<string>());
            memoryCacheMock.Set(Arg.Any<string>(), Arg.Any<List<ElectricalMarketDatapointStorageRecord>>());
            var service = new MemoryStorageService(memoryCacheMock);

            // act
            var state = service.TryCreate("TestA", new List<ElectricalMarketDatapointStorageRecord>());

            // assert
            state.Should().BeTrue();
            memoryCacheMock.Received(1).Get(Arg.Is<string>(a => a == "TestA"));
            memoryCacheMock.Received(1).Create(Arg.Is<string>(a => a == "TestA"));
            memoryCacheMock.Received(1).Set(Arg.Is<string>(a => a == "TestA"), Arg.Is<List<ElectricalMarketDatapointStorageRecord>>(a => a.Count == 0));
        }

        [Test]
        public void Creating_with_an_non_empty_list_should_add_it_to_memory_cache_and_return_true_to_indicate_success()
        {
            // arrange
            var memoryCacheMock = Substitute.For<IMemoryCacheWrapper>();
            memoryCacheMock.Get(Arg.Any<string>())
                .Returns((List<ElectricalMarketDatapointStorageRecord>?)null);
            memoryCacheMock.Create(Arg.Any<string>());
            memoryCacheMock.Set(Arg.Any<string>(), Arg.Any<List<ElectricalMarketDatapointStorageRecord>>());
            var service = new MemoryStorageService(memoryCacheMock);

            // act
            var state = service.TryCreate("TestB", new List<ElectricalMarketDatapointStorageRecord>
            {
                new ElectricalMarketDatapointStorageRecord
                {
                    PointOfTime = new DateTime(2026,11,28,13,0,0),
                    ProductionAmount = 15,
                    ConsumtionAmount = 11,
                    ExternalFlowList = new List<ElectricalMarketBiddingFlowStorageRecord>()
                },
                new ElectricalMarketDatapointStorageRecord
                {
                    PointOfTime = new DateTime(2026,11,28,13,1,0),
                    ProductionAmount = 21,
                    ConsumtionAmount = 17,
                    ExternalFlowList = new List<ElectricalMarketBiddingFlowStorageRecord>()
                }
            });

            // assert
            state.Should().BeTrue();
            memoryCacheMock.Received(1).Get(Arg.Is<string>(a => a == "TestB"));
            memoryCacheMock.Received(1).Create(Arg.Is<string>(a => a == "TestB"));
            memoryCacheMock.Received(1).Set(Arg.Is<string>(a => a == "TestB"), Arg.Is<List<ElectricalMarketDatapointStorageRecord>>(a =>
                a.Count == 2
                    && a.FirstOrDefault(x => x.PointOfTime == new DateTime(2026, 11, 28, 13, 0, 0) && x.ProductionAmount == 15 && x.ConsumtionAmount == 11) != null
                    && a.FirstOrDefault(x => x.PointOfTime == new DateTime(2026, 11, 28, 13, 1, 0) && x.ProductionAmount == 21 && x.ConsumtionAmount == 17) != null
            ));
        }

        [Test]
        public void Creating_an_existing_bidding_zone_should_fail_due_to_data_available_and_return_a_false_to_indicate_failure()
        {
            // arrange
            var memoryCacheMock = Substitute.For<IMemoryCacheWrapper>();
            memoryCacheMock.Get(Arg.Any<string>())
                .Returns(new List<ElectricalMarketDatapointStorageRecord> {
                    new ElectricalMarketDatapointStorageRecord
                    {
                        PointOfTime = new DateTime(2026,11,28,14,0,0),
                        ProductionAmount = 31,
                        ConsumtionAmount = 28,
                        ExternalFlowList = new List<ElectricalMarketBiddingFlowStorageRecord>()
                    }
                });
            memoryCacheMock.Create(Arg.Any<string>());
            memoryCacheMock.Set(Arg.Any<string>(), Arg.Any<List<ElectricalMarketDatapointStorageRecord>>());
            var service = new MemoryStorageService(memoryCacheMock);

            // act
            var state = service.TryCreate("TestC", new List<ElectricalMarketDatapointStorageRecord>());

            // assert
            state.Should().BeFalse();
            memoryCacheMock.Received(1).Get(Arg.Is<string>(a => a == "TestC"));
            memoryCacheMock.Received(0).Create(Arg.Is<string>(a => a == "TestC"));
            memoryCacheMock.Received(0).Set(Arg.Is<string>(a => a == "TestC"), Arg.Any<List<ElectricalMarketDatapointStorageRecord>>());
        }
    }
}
