using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using nrcc.main.Models;

namespace nrcc.webapi.MarketController
{
    [Route("api/[controller]")]
    [ApiController]
    public class ElectricityMarketController : ControllerBase
    {
        [HttpPost("time-series/")]
        public ActionResult CreateElectricityMarketTimeSeries()
        {
            return Ok();
        }

        [HttpGet("time-series/")]
        public ActionResult<List<ElectricityMarketDataPoint>> RetrieveElectricityMarketTimeSeries()
        {
            return Ok();
        }

        [HttpPut("time-series/")]
        public ActionResult UpdateElectricityMarketTimeSeries()
        {
            return Ok();
        }

        [HttpDelete("time-series/")]
        public ActionResult DeleteElectricityMarketTimeSeries()
        {
            return Ok();
        }
    }
}
