namespace NRCC.ElectricalMarket.Models
{
    /// <summary>
    /// Market data point for the time series
    /// </summary>
    public class BiddingZoneSource
    {
        public BiddingZoneSource()
        {
            FlowList = new List<BiddingZoneFlowDatapoint>();
        }

        public DateTime PointOfTime { get; set; }
        public int ProductionUnits { get; set; }
        public int ConsumptionUnits { get; set; }
        public int AvailableUnits => ProductionUnits - ConsumptionUnits + FlowList.Sum(f => f.UnitAmount);
        public List<BiddingZoneFlowDatapoint> FlowList { get; set; }
    }
}
