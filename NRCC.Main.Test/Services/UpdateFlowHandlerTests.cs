using System.Runtime.CompilerServices;
using FluentAssertions;
using NRCC.Storage.Models;
using NRCC.Storage.Services;
using NRCC.ElectricalMarket.Models;
using NRCC.Main.Mappers;
using NRCC.Main.Services.ElectricityMarketHandlers;
using NSubstitute;

namespace NRCC.Main.Test
{
    public class UpdateFlowHandlerTests
    {
        [Test]
        public void Missing_source_bidding_zone_should_result_in_validation_error()
        {
            // arrange
            var storageMock = Substitute.For<IMemoryStorageService>();
            storageMock.BiddingZoneMasterdata().Returns(new List<string> { "thisBiddingZone" });
            var handler = new PatchHandler(storageMock, new BiddingZoneStateMapper());
            handler.Initialize("thisBiddingZone", new BiddingZoneFlowRequest { SourceBiddingZone = "" });

            // act
            var state = handler.Validate();

            // assert
            state.Should().NotBeNull();
            state.NotFound.Should().BeTrue();
            state.ErrorMessage.Should().Be("Bidding zone is missing!");
        }

        [Test]
        public void Missing_destination_bidding_zone_should_result_in_validation_error()
        {
            // arrange
            var storageMock = Substitute.For<IMemoryStorageService>();
            var handler = new PatchHandler(storageMock, new BiddingZoneStateMapper());
            handler.Initialize("", new BiddingZoneFlowRequest { SourceBiddingZone = "x" });

            // act
            var state = handler.Validate();

            // assert
            state.Should().NotBeNull();
            state.NotFound.Should().BeTrue();
            state.ErrorMessage.Should().Be("Bidding zone is missing!");
        }

        [Test]
        public void Demand_on_surplus_where_amount_is_available_and_not_exceeding_needs_should_succeed()
        {
            // arrange
            var zoneAwithSurplusUnits = new List<ElectricalMarketDatapointStorageRecord>
            {
                new ElectricalMarketDatapointStorageRecord
                {
                    PointOfTime = new DateTime(2026,11,28,14,0,0),
                    ProductionAmount = 20,
                    ConsumptionAmount = 15,
                    ExternalFlowList = new List<ElectricalMarketBiddingFlowStorageRecord>()
                },
                new ElectricalMarketDatapointStorageRecord
                {
                    PointOfTime = new DateTime(2026,11,28,15,0,0),
                    ProductionAmount = 18,
                    ConsumptionAmount = 14,
                    ExternalFlowList = new List<ElectricalMarketBiddingFlowStorageRecord>()
                }
            };
            var zoneBwithLackingUnits = new List<ElectricalMarketDatapointStorageRecord>
            {
                new ElectricalMarketDatapointStorageRecord
                {
                    PointOfTime = new DateTime(2026,11,28,14,0,0),
                    ProductionAmount = 10,
                    ConsumptionAmount = 12,     // <---- Consumption exceeds production
                    ExternalFlowList = new List<ElectricalMarketBiddingFlowStorageRecord>()
                },
                new ElectricalMarketDatapointStorageRecord
                {
                    PointOfTime = new DateTime(2026,11,28,15,0,0),
                    ProductionAmount = 15,
                    ConsumptionAmount = 11,
                    ExternalFlowList = new List<ElectricalMarketBiddingFlowStorageRecord>()
                }
            };

            var storageMock = Substitute.For<IMemoryStorageService>();
            storageMock.BiddingZoneMasterdata().Returns(new List<string> { "ZoneA", "ZoneB" });
            storageMock.Read(Arg.Is<string>("ZoneA"), Arg.Any<DateTime>(), Arg.Any<DateTime>()).Returns(zoneAwithSurplusUnits);
            storageMock.Read(Arg.Is<string>("ZoneB"), Arg.Any<DateTime>(), Arg.Any<DateTime>()).Returns(zoneBwithLackingUnits);
            storageMock.TryUpdate(Arg.Any<string>(), Arg.Any<List<ElectricalMarketDatapointStorageRecord>>()).Returns(true);
            var handler = new PatchHandler(storageMock, new BiddingZoneStateMapper());
            // request 2 units from ZoneA to ZoneB
            handler.Initialize("ZoneB", new BiddingZoneFlowRequest
            {
                PointOfTime = new DateTime(2026, 11, 28, 14, 0, 0),
                SourceBiddingZone = "ZoneA",
                UnitAmount = 2
            });

            // act
            var state = handler.Perform();

            // assert
            state.Should().NotBeNull();
            state.IsReady.Should().BeTrue();
            storageMock.Received(1).TryUpdate(Arg.Is<string>("ZoneA"), Arg.Is<List<ElectricalMarketDatapointStorageRecord>>(a =>
                a.Count == 1
                && a.First().PointOfTime == new DateTime(2026, 11, 28, 14, 0, 0)
                && a.First().ExternalFlowList.First().Amount == -2
                && a.First().ExternalFlowList.First().BiddingZone == "ZoneB"
            ));
            storageMock.Received(1).TryUpdate(Arg.Is<string>("ZoneB"), Arg.Is<List<ElectricalMarketDatapointStorageRecord>>(a =>
                a.Count == 1
                && a.First().PointOfTime == new DateTime(2026, 11, 28, 14, 0, 0)
                && a.First().ExternalFlowList.First().Amount == 2
                && a.First().ExternalFlowList.First().BiddingZone == "ZoneA"
            ));
        }
    }
}
