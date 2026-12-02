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
            if (_storageService.TryUpdate(_biddingZone!, new List<Storage.Models.ElectricalMarketDatapointStorageRecord> { _stateMapper.MapToStorage(_datapoint) }))
            {
                return new ResponseState
                {
                    IsValid = true
                };
            }

            return new ResponseState
            {
                HasFailure = true,
                ErrorMessage = $"Updating storage failed!"
            };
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

            return new ResponseState
            {
                IsValid = true
            };
        }
    }
}
