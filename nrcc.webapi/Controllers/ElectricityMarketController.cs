using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using nrcc.main.Services;
using NRCC.ElectricalMarket.Models;

namespace nrcc.webapi.MarketController
{
    /// <summary>
    /// ELectricity market unit production, consumption and flow for bidding zones
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class ElectricityMarketController : ControllerBase
    {
        private readonly IElectricityMarketService _electricityMarketService;

        /// <summary>
        /// Manage timeseries for Electricity market
        /// </summary>
        public ElectricityMarketController(IElectricityMarketService electricityMarketService)
        {
            _electricityMarketService = electricityMarketService;
        }

        /// <summary>
        /// Create timeseries for a specific BiddingZone within a timespan
        /// </summary>
        /// <param name="biddingZone">Unique string label representing the bidding zone</param>
        [HttpPost("time-series/{biddingZone}")]
        [ProducesResponseType(typeof(void), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status500InternalServerError)]
        public ActionResult CreateElectricityMarketTimeSeries(BiddingZoneEnum biddingZone, [FromBody] List<BiddingZoneState> timeSeries)
        {
            _electricityMarketService.Create(biddingZone, timeSeries);

            return Ok();
        }

        /// <summary>
        /// Retrieve timeseries for a specific BiddingZone within a timespan
        /// </summary>
        /// <param name="biddingZone">Unique string label representing the bidding zone</param>
        [HttpGet("time-series/{biddingZone}/{fromTime}/{toTime}")]
        [ProducesResponseType(typeof(List<BiddingZoneState>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status500InternalServerError)]
        [Produces("application/json", Type = typeof(List<BiddingZoneState>))]
        public ActionResult<List<BiddingZoneState>> RetrieveElectricityMarketTimeSeries(BiddingZoneEnum biddingZone, DateTime fromTime, DateTime toTime)
        {
            var timeSeries = _electricityMarketService.Retrieve(biddingZone, fromTime, toTime);

            return Ok(timeSeries);
        }

        /// <summary>
        /// Update full content of a timeseries for a specific BiddingZone within a timespan
        /// </summary>
        /// <param name="biddingZone">Unique string label representing the bidding zone</param>
        /// <param name="timeSeries"></param>
        /// <returns></returns>
        [HttpPut("time-series/{biddingZone}")]
        [ProducesResponseType(typeof(void), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status500InternalServerError)]
        public ActionResult UpdateElectricityMarketTimeSeries(BiddingZoneEnum biddingZone, [FromBody] List<BiddingZoneState> timeSeries)
        {
            _electricityMarketService.Update(biddingZone, timeSeries);

            return Ok();
        }

        /// <summary>
        /// For a specific BiddingZone delete all data within a timespan
        /// </summary>
        /// <param name="biddingZone">Unique string label representing the bidding zone</param>
        [HttpDelete("time-series/{biddingZone}/{fromTime}/{toTime}")]
        [ProducesResponseType(typeof(void), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status500InternalServerError)]
        public ActionResult DeleteElectricityMarketTimeSeries(BiddingZoneEnum biddingZone, DateTime fromTime, DateTime toTime)
        {
            _electricityMarketService.Delete(biddingZone, fromTime, toTime);

            return Ok();
        }
    }
}
