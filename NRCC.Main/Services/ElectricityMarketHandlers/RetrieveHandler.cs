using NRCC.Storage.Services;
using NRCC.ElectricalMarket.Models;
using NRCC.Main.Mappers;
using NRCC.Main.Models;
using NRCC.Main.Helpers;

namespace NRCC.Main.Services.ElectricityMarketHandlers
{
    public class RetrieveHandler : IHandler<ResponseState<List<BiddingZoneSource>>>
    {
        private readonly IMemoryStorageService _storageService;
        private readonly IBiddingZoneStateMapper _stateMapper;
        private string _biddingZone = "";
        private DateTime _fromTime;
        private DateTime _toTime;

        public RetrieveHandler(IMemoryStorageService storageService, IBiddingZoneStateMapper stateMapper)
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

        public ResponseState<List<BiddingZoneSource>> Perform()
        {
            var records = _storageService.Read(_biddingZone, _fromTime, _toTime);

            return new ResponseState<List<BiddingZoneSource>>
            {
                IsValid = true,
                ResponseData = _stateMapper.MapToBusiness(records)
            };
        }

        public ResponseState<List<BiddingZoneSource>> Validate()
        {
            if (ValidationHelpers.BiddingZoneIsUnknown(_storageService.BiddingZoneMasterdata(), _biddingZone))
            {
                return ValidationHelpers.UnknownBiddingZoneState<ResponseState<List<BiddingZoneSource>>>(_biddingZone);
            }

            if (TimeFilteringIsMissing())
            {
                return MissingTimeFilterinState();
            }

            return new ResponseState<List<BiddingZoneSource>>
            {
                IsValid = true
            };
        }

        #region Helpers

        private bool TimeFilteringIsMissing()
        {
            return _fromTime == default || _toTime == default;
        }

        private static ResponseState<List<BiddingZoneSource>> MissingTimeFilterinState()
        {
            return new ResponseState<List<BiddingZoneSource>>
            {
                IsValid = false,
                ErrorMessage = "Time filtering is incorrect or missing!"
            };
        }

        #endregion Helpers
    }
}
