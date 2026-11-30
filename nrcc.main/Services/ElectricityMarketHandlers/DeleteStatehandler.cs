using nrcc.storage.Services;
using NRCC.ElectricalMarket.ElectricityMarketHandlers;
using NRCC.Main.Mappers;
using NRCC.Main.Models;

namespace NRCC.Main.Services.ElectricityMarketHandlers
{
    public class DeleteStatehandler : IHandler
    {
        private readonly IMemoryStorageService _storageService;
        private string _biddingZone = "";
        private DateTime _fromTime;
        private DateTime _toTime;

        public DeleteStatehandler(IMemoryStorageService storageService)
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
            if (BiddingZoneIsMissing())
            {
                return MissingBiddingZoneState();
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

        private bool BiddingZoneIsMissing()
        {
            return string.IsNullOrEmpty(_biddingZone);
        }

        private bool TimeFilteringIsMissing()
        {
            return _fromTime == default || _toTime == default;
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

        private static ResponseState MissingTimeFilterinState()
        {
            return new ResponseState
            {
                IsValid = false,
                ErrorType = ErrorStateEnum.Missing,
                ValidationErrorMessage = $"From- or to-time in time filtering is missing!"
            };
        }

        #endregion Helpers
    }
}
