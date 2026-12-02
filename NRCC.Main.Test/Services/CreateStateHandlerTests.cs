using System.Linq.Expressions;
using FluentAssertions;
using NRCC.Storage.Models;
using NRCC.Storage.Services;
using NRCC.Main.Mappers;
using NRCC.Main.Services.ElectricityMarketHandlers;
using NSubstitute;

namespace NRCC.Main.Test
{
    public class CreateStateHandlerTests
    {
        [Test]
        public void Missing_bidding_zone_should_result_in_validation_error()
        {
            // arrange
            var storageMock = Substitute.For<IMemoryStorageService>();
            var handler = new CreateHandler(storageMock, new BiddingZoneStateMapper());
            handler.Initialize("", new List<ElectricalMarket.Models.BiddingZoneSource>());

            // act
            var state = handler.Validate();

            // assert
            state.Should().NotBeNull();
            state.NotFound.Should().BeTrue();
            state.ErrorMessage.Should().Be("Bidding zone is missing!");
        }

        [Test]
        public void Timeseries_contain_point_of_times_NOT_in_whole_hours_should_result_in_validation_error()
        {
            // arrange
            var storageMock = Substitute.For<IMemoryStorageService>();
            storageMock.BiddingZoneMasterdata()
                .Returns(new List<string> { "TestTwo" });
            var handler = new CreateHandler(storageMock, new BiddingZoneStateMapper());
            handler.Initialize("TestTwo", new List<ElectricalMarket.Models.BiddingZoneSource>
            {
                new ElectricalMarket.Models.BiddingZoneSource
                {
                    PointOfTime = new DateTime(2026,11,28,18,11,12)
                }
            });

            // act
            var state = handler.Validate();

            // assert
            state.Should().NotBeNull();
            state.IsValid.Should().BeFalse();
            state.ErrorMessage.Should().Be("PointOfTime must be in hours!");
        }

        [Test]
        public void Validation_succeeds_with_correct_bidding_zone_and_hours_based_timeseries()
        {
            // arrange
            var storageMock = Substitute.For<IMemoryStorageService>();
            storageMock.BiddingZoneMasterdata()
                .Returns(new List<string> { "TestTwo" });
            var handler = new CreateHandler(storageMock, new BiddingZoneStateMapper());
            handler.Initialize("TestTwo", new List<ElectricalMarket.Models.BiddingZoneSource>
            {
                new ElectricalMarket.Models.BiddingZoneSource
                {
                    PointOfTime = new DateTime(2026,11,28,18,0,0)
                }
            });

            // act
            var state = handler.Validate();

            // assert
            state.Should().NotBeNull();
            state.IsValid.Should().BeTrue();
            state.ErrorMessage.Should().BeNull();
        }

        [Test]
        public void Perform_should_succeed_with_a_bidding_zone_timeseries_without_conflicts()
        {
            // arrange
            var storageMock = Substitute.For<IMemoryStorageService>();
            storageMock.BiddingZoneMasterdata().Returns(new List<string> { "TestTwo" });
            storageMock.Read(Arg.Any<string>(), Arg.Any<DateTime>(), Arg.Any<DateTime>())
                .Returns(new List<ElectricalMarketDatapointStorageRecord>());
            storageMock.TryUpdate(Arg.Any<string>(), Arg.Any<List<ElectricalMarketDatapointStorageRecord>>()).Returns(true);
            var handler = new CreateHandler(storageMock, new BiddingZoneStateMapper());
            handler.Initialize("TestTwo", new List<ElectricalMarket.Models.BiddingZoneSource>
            {
                new ElectricalMarket.Models.BiddingZoneSource
                {
                    PointOfTime = new DateTime(2026,11,28,18,0,0)
                }
            });

            // act
            var state = handler.Perform();

            // assert
            state.Should().NotBeNull();
            state.IsReady.Should().BeTrue();
            state.ErrorMessage.Should().BeNull();
        }
    }
}
