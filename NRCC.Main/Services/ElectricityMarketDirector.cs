using NRCC.ElectricalMarket.ElectricityMarketHandlers;
using NRCC.Main.Models;

namespace nrcc.main.Services
{
    public class ElectricityMarketDirector : IElectricityMarketDirector
    {
        public ResponseState Execute(IHandler handler)
        {
            try
            {
                var validateState = handler.Validate();
                if (validateState.IsValid == false)
                {
                    return validateState;
                }

                var performState = handler.Perform();
                return performState;
            }
            catch (Exception e)
            {
                return new ResponseState
                {
                    HasFailure = true,
                    ErrorMessage = e.Message
                };
            }
        }

        public TResponse Execute<TResponse>(IHandler<TResponse> handler)
            where TResponse : ResponseState
        {
            var validateState = handler.Validate();
            if (validateState.IsValid == false)
            {
                return validateState;
            }

            var performState = handler.Perform();
            return performState;
        }
    }
}
