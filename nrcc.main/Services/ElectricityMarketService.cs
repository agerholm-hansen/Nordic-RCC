using nrcc.storage.Services;
using NRCC.ElectricalMarket.Models;
using NRCC.Main.Mappers;
using NRCC.Main.Models;
using NRCC.Main.Services.ElectricityMarketHandlers;

namespace nrcc.main.Services
{


    public class ElectricityMarketService : IElectricityMarketService
    {
        private readonly IMemoryStorageService _storageService;
        private readonly IBiddingZoneStateMapper _stateMapper;
        private readonly IElectricityMarketDirector _director;

        public ElectricityMarketService(IMemoryStorageService storageService, IBiddingZoneStateMapper stateMapper, IElectricityMarketDirector director)
        {
            _storageService = storageService;
            _stateMapper = stateMapper;
            _director = director;
        }

        public ResponseState Create(string biddingZone, List<BiddingZoneState> timeSeries)
        {
            var handler = new CreateStateHandler(_storageService, _stateMapper);
            handler.Initialize(biddingZone, timeSeries);
            return _director.Execute(handler);
        }

        public ResponseState<List<BiddingZoneState>> Retrieve(string biddingZone, DateTime fromTime, DateTime toTime)
        {
            var handler = new RetrieveStatehandler(_storageService, _stateMapper);
            handler.Initialize(biddingZone, fromTime, toTime);
            return _director.Execute(handler);
        }

        public ResponseState Update(string biddingZone, List<BiddingZoneState> timeSeries)
        {
            var handler = new UpdateStatehandler(_storageService, _stateMapper);
            handler.Initialize(biddingZone, timeSeries);
            return _director.Execute(handler);
        }

        public ResponseState Delete(string biddingZone, DateTime fromTime, DateTime toTime)
        {
            var handler = new DeleteStatehandler(_storageService);
            handler.Initialize(biddingZone, fromTime, toTime);
            return _director.Execute(handler);
        }
    }
}
