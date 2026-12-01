using NRCC.Storage.Services;
using NRCC.ElectricalMarket.ElectricityMarketHandlers;
using NRCC.ElectricalMarket.Models;
using NRCC.Main.Mappers;
using NRCC.Main.Models;

namespace NRCC.Main.Services.ElectricityMarketHandlers
{
    public class GetBiddingZoneListHandler : IHandler<ResponseState<List<string>>>
    {
        private readonly IMemoryStorageService _storageService;
        private readonly IBiddingZoneStateMapper _stateMapper;

        public GetBiddingZoneListHandler(IMemoryStorageService storageService, IBiddingZoneStateMapper stateMapper)
        {
            _storageService = storageService;
            _stateMapper = stateMapper;
        }

        public void Initialize()
        {
        }

        public ResponseState<List<string>> Perform()
        {
            var records = _storageService.BiddingZoneMasterdata();

            return new ResponseState<List<string>>
            {
                IsValid = true,
                ResponseData = records
            };
        }

        public ResponseState<List<string>> Validate()
        {
            return new ResponseState<List<string>>
            {
                IsValid = true
            };
        }
    }
}
