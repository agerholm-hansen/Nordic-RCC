using NRCC.ElectricalMarket.Models;

namespace NRCC.Main.Models
{
    public class ResponseState
    {
        public bool IsValid { get; set; } = true;
        public bool HasFailure { get; set; }
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// No validation or error issues measured
        /// </summary>
        public bool IsReady => IsValid && HasFailure == false;
    }

    public class ResponseState<TResponse> : ResponseState
        where TResponse : class, new()
    {
        public ResponseState()
        {
            ResponseData = new TResponse();
        }

        public TResponse ResponseData { get; set; }
    }
}
