using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using nrcc.main.Models;
using nrcc.main.Services;

namespace nrcc.webapi.MarketController
{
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
        public ActionResult CreateElectricityMarketTimeSeries(string biddingZone, [FromBody] List<ElectricityMarketDataPoint> timeSeries)
        {
            _electricityMarketService.Create(biddingZone, timeSeries);

            return Ok();
        }

        /// <summary>
        /// Retrieve timeseries for a specific BiddingZone within a timespan
        /// </summary>
        /// <param name="biddingZone">Unique string label representing the bidding zone</param>
        [HttpGet("time-series/{biddingZone}/{fromTime}/{toTime}")]
        [ProducesResponseType(typeof(List<ElectricityMarketDataPoint>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status500InternalServerError)]
        [Produces("application/json", Type = typeof(List<ElectricityMarketDataPoint>))]
        public ActionResult<List<ElectricityMarketDataPoint>> RetrieveElectricityMarketTimeSeries(string biddingZone, DateTime fromTime, DateTime toTime)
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
        public ActionResult UpdateElectricityMarketTimeSeries(string biddingZone, [FromBody] List<ElectricityMarketDataPoint> timeSeries)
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
        public ActionResult DeleteElectricityMarketTimeSeries(string biddingZone, DateTime fromTime, DateTime toTime)
        {
            _electricityMarketService.Delete(biddingZone, fromTime, toTime);

            return Ok();
        }
    }
}
