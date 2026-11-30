using nrcc.storage.Services;
using NRCC.ElectricalMarket.ElectricityMarketHandlers;
using NRCC.ElectricalMarket.Models;
using NRCC.Main.Mappers;
using NRCC.Main.Models;

namespace NRCC.Main.Services.ElectricityMarketHandlers
{
    public class RetrieveStatehandler : IHandler<ResponseState<List<BiddingZoneState>>>
    {
        private readonly IMemoryStorageService _storageService;
        private readonly IBiddingZoneStateMapper _stateMapper;
        private string _biddingZone = "";
        private DateTime _fromTime;
        private DateTime _toTime;

        public RetrieveStatehandler(IMemoryStorageService storageService, IBiddingZoneStateMapper stateMapper)
        {
            _storageService = storageService;
            _stateMapper = stateMapper;
        }

        public void Initialize(string BiddingZone, DateTime fromTime, DateTime toTime)
        {
            _biddingZone = BiddingZone;
            _fromTime = fromTime;
            _toTime = toTime;
        }

        public ResponseState<List<BiddingZoneState>> Perform()
        {
            var records = _storageService.Read(_biddingZone, _fromTime, _toTime);

            return new ResponseState<List<BiddingZoneState>>
            {
                IsValid = true,
                ResponseData = _stateMapper.MapToBusiness(records)
            };
        }

        public ResponseState<List<BiddingZoneState>> Validate()
        {
            if (BiddingZoneIsMissing())
            {
                return MissingBiddingZoneState();
            }

            if (TimeFilteringIsMissing())
            {
                return MissingTimeFilterinState();
            }

            return new ResponseState<List<BiddingZoneState>>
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

        private static ResponseState<List<BiddingZoneState>> MissingBiddingZoneState()
        {
            return new ResponseState<List<BiddingZoneState>>
            {
                IsValid = false,
                ErrorType = ErrorStateEnum.Missing,
                ValidationErrorMessage = $"Bidding zone is missing!"
            };
        }

        private static ResponseState<List<BiddingZoneState>> MissingTimeFilterinState()
        {
            return new ResponseState<List<BiddingZoneState>>
            {
                IsValid = false,
                ErrorType = ErrorStateEnum.Missing,
                ValidationErrorMessage = $"From- or to-time in time filtering is missing!"
            };
        }

        #endregion Helpers
    }
}
