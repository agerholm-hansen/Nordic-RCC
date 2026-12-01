namespace NRCC.Main.Models
{
    public class ResponseState
    {
        public bool IsValid { get; set; } = true;
        public bool NotFound { get; set; }
        public bool HasFailure { get; set; }
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// True if no validation or error issues found
        /// </summary>
        public bool IsReady => IsValid && NotFound == false && HasFailure == false;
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
