using NRCC.Storage.Services;
using NRCC.ElectricalMarket.Models;
using NRCC.Main.Mappers;
using NRCC.Main.Models;
using NRCC.Main.Helpers;

namespace NRCC.Main.Services.ElectricityMarketHandlers
{
    public class UpdateHandler : IHandler
    {
        private readonly IMemoryStorageService _storageService;
        private readonly IBiddingZoneStateMapper _stateMapper;
        private string? _biddingZone;
        private BiddingZoneSource _datapoint;

        public UpdateHandler(IMemoryStorageService storageService, IBiddingZoneStateMapper stateMapper)
        {
            _storageService = storageService;
            _stateMapper = stateMapper;
        }

        public void Initialize(string BiddingZone, BiddingZoneSource dataPoint)
        {
            _biddingZone = BiddingZone;
            _datapoint = dataPoint;
        }

        public ResponseState Perform()
        {
            foreach (var flow in _datapoint.FlowList)
            {
                var externalBiddingZoneDatapoint = _storageService.Read(flow.ExternalBiddingZone, _datapoint.PointOfTime, _datapoint.PointOfTime).FirstOrDefault();

                if (externalBiddingZoneDatapoint == null)
                {
                    return MissingExternalBiddingZoneData(flow);
                }

                var otherBiddingZoneDatapoint = _stateMapper.MapToBusiness(externalBiddingZoneDatapoint);
                otherBiddingZoneDatapoint.FlowList = UpdateFlowList(otherBiddingZoneDatapoint.FlowList, flow.UnitAmount);

                if (otherBiddingZoneDatapoint.AvailableUnits < 0)
                {
                    return RequestingMoreThanAvailable(flow);
                }

                if (flow.UnitAmount > 0 && _datapoint.AvailableUnits > 0)
                {
                    return RequestingMoreThanNeeded(flow);
                }

                if (TryUpdating(flow.ExternalBiddingZone!, otherBiddingZoneDatapoint) == false)
                {
                    return StorageFailedState();
                }
            }

            if (TryUpdating(_biddingZone!, _datapoint))
            {
                return new ResponseState { IsValid = true };
            }

            return StorageFailedState(); ;
        }

        public ResponseState Validate()
        {
            if (ValidationHelpers.BiddingZoneIsUnknown(_storageService.BiddingZoneMasterdata(), _biddingZone))
            {
                return ValidationHelpers.UnknownBiddingZoneState(_biddingZone ?? "");
            }

            if (ValidationHelpers.WrongTimeResolution(_datapoint.PointOfTime))
            {
                return ValidationHelpers.IncorrectDateTimeResolutionState();
            }

            if (HasDuplicates())
            {
                return DuplicatesFoundState();
            }

            return new ResponseState
            {
                IsValid = true
            };
        }

        #region Helpers

        private bool HasDuplicates()
        {
            return _datapoint.FlowList.Count != _datapoint.FlowList.Select(f => f.ExternalBiddingZone).Distinct().Count();
        }

        private ResponseState DuplicatesFoundState()
        {
            return new ResponseState
            {
                IsValid = false,
                ErrorMessage = "Bidding zone flow list contains duplicate bidding zone references"
            };
        }

        private ResponseState RequestingMoreThanNeeded(BiddingZoneFlowDatapoint flow)
        {
            return new ResponseState
            {
                IsValid = false,
                ErrorMessage = $"Attempting to request more units ({flow.UnitAmount}) than current bidding zone '{_biddingZone}' requires!"
            };
        }

        private static ResponseState RequestingMoreThanAvailable(BiddingZoneFlowDatapoint flow)
        {
            return new ResponseState
            {
                IsValid = false,
                ErrorMessage = $"Attempting to request more units ({flow.UnitAmount}) than bidding zone '{flow.ExternalBiddingZone}' has available)!"
            };
        }

        private List<BiddingZoneFlowDatapoint> UpdateFlowList(List<BiddingZoneFlowDatapoint> otherBiddingZoneFlow, int unitAmount)
        {
            return otherBiddingZoneFlow
                .Where(f => f.ExternalBiddingZone != _biddingZone)
                .Append(new BiddingZoneFlowDatapoint
                {
                    ExternalBiddingZone = _biddingZone,
                    UnitAmount = -unitAmount
                })
                .ToList();
        }

        private ResponseState MissingExternalBiddingZoneData(BiddingZoneFlowDatapoint flow)
        {
            return new ResponseState
            {
                IsValid = false,
                ErrorMessage = $"Other flow bidding zone '{flow.ExternalBiddingZone}' does not have data for time '{_datapoint.PointOfTime.ToString("yyyy-MM-dd HH:mm:ss")}'!"
            };
        }

        private static ResponseState StorageFailedState()
        {
            return new ResponseState
            {
                HasFailure = true,
                ErrorMessage = $"Updating storage failed!"
            };
        }

        private bool TryUpdating(string biddingZone, BiddingZoneSource biddingZoneDatapoint)
        {
            return _storageService.TryUpdate(biddingZone, new List<Storage.Models.ElectricalMarketDatapointStorageRecord> { _stateMapper.MapToStorage(biddingZoneDatapoint) });
        }

        #endregion Helpers
    }
}
