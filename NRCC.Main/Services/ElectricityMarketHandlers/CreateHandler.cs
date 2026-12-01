using NRCC.Storage.Services;
using NRCC.ElectricalMarket.Models;
using NRCC.Main.Mappers;
using NRCC.Main.Models;
using NRCC.Main.Helpers;

namespace NRCC.Main.Services.ElectricityMarketHandlers
{
    public class CreateHandler : IHandler
    {
        private readonly IMemoryStorageService _storageService;
        private readonly IBiddingZoneStateMapper _stateMapper;
        private string? _biddingZone;
        private List<BiddingZoneSource> _timeSeries;

        public CreateHandler(IMemoryStorageService storageService, IBiddingZoneStateMapper stateMapper)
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
                ErrorMessage = $"Bidding zone already exists!"
            };
        }

        public ResponseState Validate()
        {
            if (ValidationHelpers.BiddingZoneIsUnknown(_storageService.BiddingZoneMasterdata(), _biddingZone))
            {
                return ValidationHelpers.UnknownBiddingZoneState(_biddingZone ?? "");
            }

            if (WrongTimeseriesTimeResolution())
            {
                return ValidationHelpers.IncorrectDateTimeResolutionState();
            }

            return new ResponseState
            {
                IsValid = true
            };
        }


        #region Helpers

        private bool WrongTimeseriesTimeResolution()
        {
            return _timeSeries.Any(t => ValidationHelpers.WrongTimeResolution(t.PointOfTime));
        }

        #endregion Helpers
    }
}
