namespace NRCC.ElectricalMarket.Models
{
    /// <summary>
    /// Market data point for the time series
    /// </summary>
    public class BiddingZoneState
    {
        public DateTime PointOfTime { get; set; }
        public int ProductionUnits { get; set; }
        public int ConsumtionUnits { get; set; }
    }
}
