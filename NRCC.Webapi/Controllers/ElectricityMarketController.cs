using Microsoft.AspNetCore.Mvc;
using NRCC.Main.Services;
using NRCC.ElectricalMarket.Models;
using NRCC.Main.Models;

namespace nrcc.webapi.MarketController
{
    /// <summary>
    /// Electricity market unit production, consumption and flow for bidding zones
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
        /// Get list of available bidding zones
        /// </summary>
        [HttpGet("bidding-zone")]
        [ProducesResponseType(typeof(void), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status500InternalServerError)]
        public ActionResult CreateElectricityMarketTimeSeries()
        {
            var state = _electricityMarketService.GetBiddingZoneMasterdata();

            if (state.IsReady)
            {
                return Ok(state.ResponseData);
            }

            return DetermineUnsuccessfullActionResult(state);
        }

        /// <summary>
        /// Create timeseries for a specific BiddingZone within a timespan
        /// </summary>
        /// <param name="biddingZone">Unique string label representing the bidding zone</param>
        /// <param name="timeSeries">Timeseries for the bidding zone production and consumption</param>
        [HttpPost("bidding-zone/{biddingZone}")]
        [ProducesResponseType(typeof(void), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status500InternalServerError)]
        public ActionResult CreateElectricityMarketTimeSeries(string biddingZone, [FromBody] List<BiddingZoneSource> timeSeries)
        {
            var state = _electricityMarketService.Create(biddingZone, timeSeries);

            if (state.IsReady)
            {
                return Ok();
            }

            return DetermineUnsuccessfullActionResult(state);
        }

        /// <summary>
        /// Retrieve timeseries for a specific BiddingZone within a timespan
        /// </summary>
        /// <param name="biddingZone">name the bidding zone</param>
        /// <param name="fromTime">Initial time for the timeseries</param>
        /// <param name="toTime">Final time for the timeseries</param>
        [HttpGet("bidding-zone/{biddingZone}")]
        [ProducesResponseType(typeof(List<BiddingZoneSource>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status500InternalServerError)]
        [Produces("application/json", Type = typeof(List<BiddingZoneSource>))]
        public ActionResult<List<BiddingZoneSource>> RetrieveElectricityMarketTimeSeries(string biddingZone, DateTime fromTime, DateTime toTime)
        {
            var state = _electricityMarketService.Retrieve(biddingZone, fromTime, toTime);

            if (state.IsReady)
            {
                return Ok(state.ResponseData);
            }

            return DetermineUnsuccessfullActionResult(state);
        }

        /// <summary>
        /// Update production and consumption timeseries for a source BiddingZone within a timespan
        /// </summary>
        /// <param name="biddingZone">name the bidding zone</param>
        /// <param name="timeSeries"></param>
        /// <returns></returns>
        [HttpPatch("bidding-zone/{biddingZone}")]
        [ProducesResponseType(typeof(void), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status500InternalServerError)]
        public ActionResult UpdateElectricityMarketTimeSeries(string biddingZone, [FromBody] List<BiddingZoneSource> timeSeries)
        {
            var state = _electricityMarketService.Update(biddingZone, timeSeries);

            if (state.IsReady)
            {
                return Ok();
            }

            return DetermineUnsuccessfullActionResult(state);
        }

        /// <summary>
        /// Update flow between two bidding zones
        /// </summary>
        /// <param name="biddingZone">Name the source bidding zone</param>
        /// <returns></returns>
        [HttpGet("bidding-zone/{biddingZone}/flow/")]
        [ProducesResponseType(typeof(void), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status500InternalServerError)]
        public ActionResult GetElectricityMarketFlow(string biddingZone, [FromBody] BiddingZoneFlowRequest flowDatapoint)
        {
            var state = _electricityMarketService.Update(biddingZone, flowDatapoint.SourceBiddingZone, flowDatapoint);

            if (state.IsReady)
            {
                return Ok();
            }

            return DetermineUnsuccessfullActionResult(state);
        }

        /// <summary>
        /// Update flow between two bidding zones
        /// </summary>
        /// <param name="biddingZone">Name the source bidding zone</param>
        /// <returns></returns>
        [HttpPut("bidding-zone/{biddingZone}/flow/")]
        [ProducesResponseType(typeof(void), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status500InternalServerError)]
        public ActionResult UpdateElectricityMarketFlow(string biddingZone, [FromBody] BiddingZoneFlowRequest flowDatapoint)
        {
            var state = _electricityMarketService.Update(biddingZone, flowDatapoint.SourceBiddingZone, flowDatapoint);

            if (state.IsReady)
            {
                return Ok();
            }

            return DetermineUnsuccessfullActionResult(state);
        }

        /// <summary>
        /// For a specific BiddingZone delete all data within a timespan
        /// </summary>
        /// <param name="biddingZone">name the bidding zone</param>
        /// <param name="fromTime">Initial time for the timeseries</param>
        /// <param name="toTime">Final time for the timeseries</param>
        [HttpDelete("bidding-zone/{biddingZone}")]
        [ProducesResponseType(typeof(void), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status500InternalServerError)]
        public ActionResult DeleteElectricityMarketTimeSeries(string biddingZone, DateTime fromTime, DateTime toTime)
        {
            var state = _electricityMarketService.Delete(biddingZone, fromTime, toTime);

            if (state.IsReady)
            {
                return Ok();
            }

            return DetermineUnsuccessfullActionResult(state);
        }

        #region Helpers

        private ActionResult DetermineUnsuccessfullActionResult(ResponseState state)
        {
            if (state.HasFailure)
            {
                return StatusCode(500, state.ErrorMessage);
            }

            return BadRequest(state.ErrorMessage);
        }

        #endregion Helpers
    }
}
