using NRCC.Main.Models;

namespace NRCC.Main.Helpers
{
    public static class ValidationHelpers
    {
        public static bool BiddingZoneIsUnknown(List<string> masterdataList, string? biddingZone)
        {
            return string.IsNullOrEmpty(biddingZone) ? true : masterdataList.Contains(biddingZone) == false;
        }

        public static ResponseState UnknownBiddingZoneState(string? biddingZoneName)
        {
            var message = string.IsNullOrEmpty(biddingZoneName) ? $"Bidding zone is missing!" : $"Bidding zone '{biddingZoneName}' is not known!";

            return new ResponseState
            {
                NotFound = true,
                ErrorMessage = message
            };
        }

        public static TResponseState UnknownBiddingZoneState<TResponseState>(string? biddingZoneName) where TResponseState : ResponseState, new()
        {
            var message = string.IsNullOrEmpty(biddingZoneName) ? $"Bidding zone is missing!" : $"Bidding zone '{biddingZoneName}' is not known!";

            return new TResponseState
            {
                NotFound = true,
                ErrorMessage = message
            };
        }

        /// <summary>
        /// Validate time to be in whole hours.
        /// </summary>
        /// <param name="time"></param>
        /// <returns>True is time is NOT is whole hours</returns>
        public static bool WrongTimeResolution(DateTime time)
        {
            return time.TimeOfDay.Ticks % TimeSpan.TicksPerHour != 0;
        }

        public static ResponseState IncorrectDateTimeResolutionState()
        {
            return new ResponseState
            {
                IsValid = false,
                ErrorMessage = $"PointOfTime must be in hours!"
            };
        }
    }
}
