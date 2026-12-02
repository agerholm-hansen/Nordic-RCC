using NRCC.Storage.Services;
using NRCC.ElectricalMarket.Models;
using NRCC.Main.Mappers;
using NRCC.Main.Models;
using NRCC.Main.Helpers;
using NRCC.Storage.Models;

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
            var existingTimeseries = ReadExistingTimeseries();
            if (TimeseriesHasOverlap(existingTimeseries.Select(c => c.PointOfTime), _timeSeries.Select(n => n.PointOfTime)))
            {
                return new ResponseState
                {
                    IsValid = false,
                    ErrorMessage = "Creating timeseries failed! Collision with exist timeseries!"
                };
            }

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
                ErrorMessage = $"Creating in storage failed!"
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

        private bool TimeseriesHasOverlap(IEnumerable<DateTime> dateListOne, IEnumerable<DateTime> dateListTwo)
        {
            return dateListOne.Intersect(dateListTwo).Count() > 0;
        }

        private List<BiddingZoneSource> ReadExistingTimeseries()
        {
            var minTime = _timeSeries.Min(x => x.PointOfTime);
            var maxTime = _timeSeries.Max(x => x.PointOfTime);
            var currentTimeseries = _storageService.Read(_biddingZone!, minTime, maxTime);
            return _stateMapper.MapToBusiness(currentTimeseries);
        }

        #endregion Helpers
    }
}
