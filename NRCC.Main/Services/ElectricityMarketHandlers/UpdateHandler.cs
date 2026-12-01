using NRCC.Storage.Services;
using NRCC.ElectricalMarket.ElectricityMarketHandlers;
using NRCC.ElectricalMarket.Models;
using NRCC.Main.Mappers;
using NRCC.Main.Models;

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
                ErrorMessage = $"Bidding zones '{_biddingZone}' was not found!"
            };
        }

        public ResponseState Report()
        {
            return new ResponseState
            {
                IsValid = true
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
            return string.IsNullOrEmpty(_biddingZone);
        }

        private bool TimeIsInWholeHours()
        {
            return _datapoint.PointOfTime.TimeOfDay.Ticks % TimeSpan.TicksPerHour == 0;
        }

        #endregion Helpers
    }
}
