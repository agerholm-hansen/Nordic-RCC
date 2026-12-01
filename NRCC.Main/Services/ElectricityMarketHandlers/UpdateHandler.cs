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
        private List<BiddingZoneSource> _timeSeries;

        public UpdateHandler(IMemoryStorageService storageService, IBiddingZoneStateMapper stateMapper)
        {
            _storageService = storageService;
            _stateMapper = stateMapper;
            _timeSeries = new List<BiddingZoneSource>();
        }

        public void Initialize(string BiddingZone, List<BiddingZoneSource> timeSeries)
        {
            _biddingZone = BiddingZone;
            _timeSeries = timeSeries;
        }

        public ResponseState Perform()
        {
            if (_storageService.TryUpdate(_biddingZone!, _stateMapper.MapToStorage(_timeSeries)))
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
            return _timeSeries.Any(t => t.PointOfTime.TimeOfDay.Ticks % TimeSpan.TicksPerHour == 0);
        }

        #endregion Helpers
    }
}
