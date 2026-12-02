using NRCC.Storage.Models;
using NRCC.Storage.Services;
using NRCC.ElectricalMarket.Models;
using NRCC.Main.Mappers;
using NRCC.Main.Models;
using NRCC.Main.Helpers;

namespace NRCC.Main.Services.ElectricityMarketHandlers
{
    public class PatchHandler : IHandler
    {
        private readonly IMemoryStorageService _storageService;
        private readonly IBiddingZoneStateMapper _stateMapper;
        private string _biddingZone = "";
        private BiddingZoneFlowRequest _datapoint;

        public PatchHandler(IMemoryStorageService storageService, IBiddingZoneStateMapper stateMapper)
        {
            _storageService = storageService;
            _stateMapper = stateMapper;
        }

        public void Initialize(string biddingZone, BiddingZoneFlowRequest datapoint)
        {
            _biddingZone = biddingZone;
            _datapoint = datapoint;
        }

        public ResponseState Perform()
        {
            var sourceDatapoint = _stateMapper.MapToBusiness(_storageService.Read(_datapoint.SourceBiddingZone, _datapoint.PointOfTime, _datapoint.PointOfTime)).FirstOrDefault();
            var destinationDatapoint = _stateMapper.MapToBusiness(_storageService.Read(_biddingZone, _datapoint.PointOfTime, _datapoint.PointOfTime)).FirstOrDefault();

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

            if (TryUpdate(_datapoint.SourceBiddingZone, _stateMapper.MapToStorage(sourceDatapoint)) && TryUpdate(_biddingZone, _stateMapper.MapToStorage(destinationDatapoint)))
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
            if (ValidationHelpers.BiddingZoneIsUnknown(_storageService.BiddingZoneMasterdata(), _biddingZone))
            {
                return ValidationHelpers.UnknownBiddingZoneState(_biddingZone ?? "");
            }

            if (ValidationHelpers.BiddingZoneIsUnknown(_storageService.BiddingZoneMasterdata(), _datapoint.SourceBiddingZone))
            {
                return ValidationHelpers.UnknownBiddingZoneState(_datapoint.SourceBiddingZone ?? "");
            }

            if (ValidationHelpers.WrongTimeResolution(_datapoint.PointOfTime))
            {
                return ValidationHelpers.IncorrectDateTimeResolutionState();
            }

            return new ResponseState
            {
                IsValid = true
            };
        }

        #region Helpers

        private bool TryUpdate(string biddingZone, ElectricalMarketDatapointStorageRecord biddingZoneDataPoint)
        {
            return _storageService.TryUpdate(biddingZone, new List<ElectricalMarketDatapointStorageRecord> { biddingZoneDataPoint });
        }

        private bool TryUpdateAll(ElectricalMarketDatapointStorageRecord sourceDatapoint, ElectricalMarketDatapointStorageRecord destinationDatapoint)
        {
            return _storageService.TryUpdate(_datapoint.SourceBiddingZone!, new List<ElectricalMarketDatapointStorageRecord> { sourceDatapoint }) &&
                        _storageService.TryUpdate(_biddingZone!, new List<ElectricalMarketDatapointStorageRecord> { destinationDatapoint });
        }

        /// <summary>
        /// Update content of source (other) bidding zone flow with reference to current bidding flow
        /// </summary>
        private List<BiddingZoneFlowDatapoint> UpdateSourceFlow(List<BiddingZoneFlowDatapoint> flowDatapointList)
        {
            // Register the negative amount of units for the source since it provides the units
            return flowDatapointList
                .Where(f => f.ExternalBiddingZone != _biddingZone)
                .Append(new BiddingZoneFlowDatapoint
                {
                    ExternalBiddingZone = _biddingZone,
                    UnitAmount = -_datapoint.UnitAmount
                })
                .ToList();
        }

        /// <summary>
        /// Update content of destination (current) bidding zone flow with reference to other bidding flow
        /// </summary>
        private List<BiddingZoneFlowDatapoint> UpdateDestinationFlow(List<BiddingZoneFlowDatapoint> flowDatapointList)
        {
            return flowDatapointList
                .Where(f => f.ExternalBiddingZone != _datapoint.SourceBiddingZone)
                .Append(new BiddingZoneFlowDatapoint
                {
                    ExternalBiddingZone = _datapoint.SourceBiddingZone,
                    UnitAmount = _datapoint.UnitAmount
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
                    ErrorMessage = $"Demanding more units that source '{_datapoint.SourceBiddingZone}' has available at this point in time '{_datapoint.PointOfTime.ToString("yyyy-MM-dd HH:mm:ss")}'!"
                };

                return false;
            }

            if (destinationDatapoint.AvailableUnits > 0)
            {
                responseState = new ResponseState
                {
                    IsValid = false,
                    ErrorMessage = $"Demanding more units that destination '{_biddingZone}' needs at this point in time '{_datapoint.PointOfTime.ToString("yyyy-MM-dd HH:mm:ss")}'"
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
                    ErrorMessage = $"Data from BiddingZone '{_biddingZone}' or '{_datapoint.SourceBiddingZone}' is not available at '{_datapoint.PointOfTime.ToString("yyyy-MM-dd HH:mm:ss")}'!"
                };

                return false;
            }

            reponseState = null;
            return true;
        }

        #endregion Helpers
    }
}
