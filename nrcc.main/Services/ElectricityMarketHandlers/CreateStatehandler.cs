using nrcc.storage.Services;
using NRCC.ElectricalMarket.ElectricityMarketHandlers;
using NRCC.ElectricalMarket.Models;
using NRCC.Main.Mappers;
using NRCC.Main.Models;

namespace NRCC.Main.Services.ElectricityMarketHandlers
{
    public class CreateStateHandler : IHandler
    {
        private readonly IMemoryStorageService _storageService;
        private readonly IBiddingZoneStateMapper _stateMapper;
        private string? _biddingZone;
        private List<BiddingZoneState> _timeSeries;

        public CreateStateHandler(IMemoryStorageService storageService, IBiddingZoneStateMapper stateMapper)
        {
            _storageService = storageService;
            _stateMapper = stateMapper;
            _timeSeries = new List<BiddingZoneState>();
        }

        public void Initialize(string BiddingZone, List<BiddingZoneState> timeSeries)
        {
            _biddingZone = BiddingZone;
            _timeSeries = timeSeries;
        }

        public ResponseState Perform()
        {
            if (_storageService.TryCreate(_biddingZone!, _stateMapper.MapToStorage(_timeSeries)))
            {
                return new ResponseState
                {
                    IsValid = true
                };
            }

            return new ResponseState
            {
                IsValid = false,
                ErrorType = ErrorStateEnum.AlreadyExists,
                ValidationErrorMessage = $"Bidding zone already exists!"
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
                ErrorType = ErrorStateEnum.IncorrectFormat,
                ValidationErrorMessage = $"PointOfTime must be in hours!"
            };
        }

        private static ResponseState MissingBiddingZoneState()
        {
            return new ResponseState
            {
                IsValid = false,
                ErrorType = ErrorStateEnum.Missing,
                ValidationErrorMessage = $"Bidding zone is missing!"
            };
        }

        private bool BiddingZoneIsMissing()
        {
            return string.IsNullOrEmpty(_biddingZone);
        }

        private bool TimeIsInWholeHours()
        {
            return _timeSeries.Any(t => t.PointOfTime.TimeOfDay.Ticks % TimeSpan.TicksPerHour == 0);
        }

        #endregion Helpers
    }
}
