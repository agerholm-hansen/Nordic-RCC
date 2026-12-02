using NRCC.Storage.Services;
using NRCC.Main.Models;
using NRCC.Main.Helpers;

namespace NRCC.Main.Services.ElectricityMarketHandlers
{
    public class DeleteHandler : IHandler
    {
        private readonly IMemoryStorageService _storageService;
        private string _biddingZone = "";
        private DateTime _fromTime;
        private DateTime _toTime;

        public DeleteHandler(IMemoryStorageService storageService)
        {
            _storageService = storageService;
        }

        public void Initialize(string BiddingZone, DateTime fromTime, DateTime toTime)
        {
            _biddingZone = BiddingZone;
            _fromTime = fromTime;
            _toTime = toTime;
        }

        public ResponseState Perform()
        {
            _storageService.Delete(_biddingZone, _fromTime, _toTime);

            return new ResponseState
            {
                IsValid = true
            };
        }

        public ResponseState Validate()
        {
            if (ValidationHelpers.BiddingZoneIsUnknown(_storageService.BiddingZoneMasterdata(), _biddingZone))
            {
                return ValidationHelpers.UnknownBiddingZoneState(_biddingZone);
            }

            if (TimeFilteringIsMissing())
            {
                return MissingTimeFilterinState();
            }

            return new ResponseState
            {
                IsValid = true
            };
        }

        #region Helpers

        private bool TimeFilteringIsMissing()
        {
            return _fromTime == default || _toTime == default;
        }

        private static ResponseState MissingTimeFilterinState()
        {
            return new ResponseState
            {
                IsValid = false,
                ErrorMessage = "Time filtering is incorrect or missing!"
            };
        }

        #endregion Helpers
    }
}
