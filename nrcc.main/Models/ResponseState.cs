using NRCC.ElectricalMarket.Models;

namespace NRCC.Main.Models
{
    public class ResponseState
    {
        public bool IsValid { get; set; }
        public ErrorStateEnum? ErrorType { get; set; }
        public string? ValidationErrorMessage { get; set; }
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
