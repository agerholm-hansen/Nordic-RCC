namespace nrcc.main.Models
{
    /// <summary>
    /// Market data point for the time series
    /// </summary>
    public class ElectricityMarketDataPoint
    {
        public ElectricityMarketDataPoint()
        {
            ExternalFlowList = new List<ElectrivityMarketExternalFlow>();
        }

        public DateTime PointOfTime { get; set; }
        public decimal Production { get; set; }
        public decimal Consumtion { get; set; }
        public List<ElectrivityMarketExternalFlow> ExternalFlowList { get; set; }
    }
}
