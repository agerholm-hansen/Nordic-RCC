using NRCC.Storage.Services;
using NRCC.ElectricalMarket.Models;
using NRCC.Main.Mappers;
using NRCC.Main.Models;
using NRCC.Main.Services.ElectricityMarketHandlers;

namespace NRCC.Main.Services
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

        public ResponseState<List<string>> GetBiddingZoneMasterdata()
        {
            var handler = new GetBiddingZoneListHandler(_storageService, _stateMapper);
            handler.Initialize();
            return _director.Execute(handler);
        }

        public ResponseState Create(string biddingZone, List<BiddingZoneSource> timeSeries)
        {
            var handler = new CreateHandler(_storageService, _stateMapper);
            handler.Initialize(biddingZone, timeSeries);
            return _director.Execute(handler);
        }

        public ResponseState<List<BiddingZoneSource>> Retrieve(string biddingZone, DateTime fromTime, DateTime toTime)
        {
            var handler = new RetrieveHandler(_storageService, _stateMapper);
            handler.Initialize(biddingZone, fromTime, toTime);
            return _director.Execute(handler);
        }

        public ResponseState Update(string biddingZone, List<BiddingZoneSource> timeSeries)
        {
            var handler = new UpdateHandler(_storageService, _stateMapper);
            handler.Initialize(biddingZone, timeSeries);
            return _director.Execute(handler);
        }

        public ResponseState Update(string fromBiddingZone, string toBiddingZone, BiddingZoneFlowRequest flowRequest)
        {
            var handler = new UpdateFlowHandler(_storageService, _stateMapper);
            handler.Initialize(fromBiddingZone, toBiddingZone, flowRequest);
            return _director.Execute(handler);
        }

        public ResponseState Delete(string biddingZone, DateTime fromTime, DateTime toTime)
        {
            var handler = new DeleteHandler(_storageService);
            handler.Initialize(biddingZone, fromTime, toTime);
            return _director.Execute(handler);
        }
    }
}
