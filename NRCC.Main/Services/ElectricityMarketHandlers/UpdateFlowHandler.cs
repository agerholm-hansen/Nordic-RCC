using nrcc.storage.Models;
using nrcc.storage.Services;
using NRCC.ElectricalMarket.ElectricityMarketHandlers;
using NRCC.ElectricalMarket.Models;
using NRCC.Main.Mappers;
using NRCC.Main.Models;

namespace NRCC.Main.Services.ElectricityMarketHandlers
{
    public class UpdateFlowHandler : IHandler
    {
        private readonly IMemoryStorageService _storageService;
        private readonly IBiddingZoneStateMapper _stateMapper;
        private string _sourceBiddingZone = "";
        private string _destinationBiddingZone = "";
        private BiddingZoneFlowRequest _flowDatapoint;

        public UpdateFlowHandler(IMemoryStorageService storageService, IBiddingZoneStateMapper stateMapper)
        {
            _storageService = storageService;
            _stateMapper = stateMapper;
        }

        public void Initialize(string sourceBiddingZone, string destinationBiddingZone, BiddingZoneFlowRequest flowDatapoint)
        {
            _sourceBiddingZone = sourceBiddingZone;
            _destinationBiddingZone = destinationBiddingZone;
            _flowDatapoint = flowDatapoint;
        }

        public ResponseState Perform()
        {
            var sourceDatapoint = _stateMapper.MapToBusiness(_storageService.Read(_sourceBiddingZone, _flowDatapoint.PointOfTime, _flowDatapoint.PointOfTime)).FirstOrDefault();
            var destinationDatapoint = _stateMapper.MapToBusiness(_storageService.Read(_destinationBiddingZone, _flowDatapoint.PointOfTime, _flowDatapoint.PointOfTime)).FirstOrDefault();

            if (ValidateFlowFromStorage(sourceDatapoint, destinationDatapoint, out var responseStateReadStorage) == false)
            {
                return responseStateReadStorage!;
            }

            sourceDatapoint!.FlowList = UpdateSourceFlow(sourceDatapoint.FlowList);
            destinationDatapoint!.FlowList = UpdateDestinationFlow(destinationDatapoint.FlowList);

            if (ValidateAvailableUnits(sourceDatapoint, destinationDatapoint, out var responseStateForAvailableUnits) == false)
            {
                return responseStateForAvailableUnits!;
            }

            if (TryUpdateAll(_stateMapper.MapToStorage(sourceDatapoint), _stateMapper.MapToStorage(destinationDatapoint)))
            {
                return new ResponseState
                {
                    IsValid = true
                };
            }

            return new ResponseState
            {
                HasFailure = true,
                ErrorMessage = $"Storage for updating bidding zone flow failed!"
            };
        }

        public ResponseState Validate()
        {
            if (BiddingZoneIsMissing())
            {
                return MissingBiddingZoneState();
            }

            if (TimeIsInWholeHours() == false)
            {
                return UnexpectedDateTimeFormat();
            }

            return new ResponseState
            {
                IsValid = true
            };
        }

        #region Helpers

        private static ResponseState UnexpectedDateTimeFormat()
        {
            return new ResponseState
            {
                IsValid = false,
                ErrorMessage = $"PointOfTime must be in hours!"
            };
        }

        private static ResponseState MissingBiddingZoneState()
        {
            return new ResponseState
            {
                IsValid = false,
                ErrorMessage = $"Bidding zone is missing!"
            };
        }

        private bool BiddingZoneIsMissing()
        {
            return string.IsNullOrEmpty(_sourceBiddingZone) || string.IsNullOrEmpty(_destinationBiddingZone);
        }

        private bool TimeIsInWholeHours()
        {
            return _flowDatapoint.PointOfTime.TimeOfDay.Ticks % TimeSpan.TicksPerHour == 0;
        }

        private bool TryUpdateAll(ElectricalMarketDatapointStorageRecord sourceDatapoint, ElectricalMarketDatapointStorageRecord destinationDatapoint)
        {
            return _storageService.TryUpdate(_sourceBiddingZone!, new List<ElectricalMarketDatapointStorageRecord> { sourceDatapoint }) &&
                        _storageService.TryUpdate(_destinationBiddingZone!, new List<ElectricalMarketDatapointStorageRecord> { destinationDatapoint });
        }

        private List<BiddingZoneFlowDatapoint> UpdateSourceFlow(List<BiddingZoneFlowDatapoint> flowDatapointList)
        {
            // Register the negative amount of units for the source since it provides the units
            return flowDatapointList
                .Where(f => f.ExternalBiddingZone != _destinationBiddingZone)
                .Append(new BiddingZoneFlowDatapoint
                {
                    ExternalBiddingZone = _destinationBiddingZone,
                    UnitAmount = -_flowDatapoint.UnitAmount
                })
                .ToList();
        }

        private List<BiddingZoneFlowDatapoint> UpdateDestinationFlow(List<BiddingZoneFlowDatapoint> flowDatapointList)
        {
            return flowDatapointList
                .Where(f => f.ExternalBiddingZone != _sourceBiddingZone)
                .Append(new BiddingZoneFlowDatapoint
                {
                    ExternalBiddingZone = _sourceBiddingZone,
                    UnitAmount = _flowDatapoint.UnitAmount
                })
                .ToList();
        }

        private bool ValidateAvailableUnits(BiddingZoneSource sourceDatapoint, BiddingZoneSource destinationDatapoint, out ResponseState? responseState)
        {
            if (sourceDatapoint.AvailableUnits < 0)
            {
                responseState = new ResponseState
                {
                    IsValid = false,
                    ErrorMessage = "Demanding more units that source has available at this point in time"
                };

                return false;
            }

            if (destinationDatapoint.AvailableUnits > 0)
            {
                responseState = new ResponseState
                {
                    IsValid = false,
                    ErrorMessage = "Demanding more units that destination needs at this point in time"
                };

                return false;
            }

            responseState = null;
            return true;
        }

        private bool ValidateFlowFromStorage(BiddingZoneSource? sourceDatapoint, BiddingZoneSource? destinationDatapoint, out ResponseState? reponseState)
        {
            if (sourceDatapoint == null || destinationDatapoint == null)
            {
                reponseState = new ResponseState
                {
                    IsValid = false,
                    ErrorMessage = $"Data from BiddingZone '{_sourceBiddingZone}' or '{_destinationBiddingZone}' is not available at '{_flowDatapoint.PointOfTime.ToString("yyyy-MM-DD HH:mm:ss")}'!"
                };

                return false;
            }

            reponseState = null;
            return true;
        }

        #endregion Helpers
    }
}
