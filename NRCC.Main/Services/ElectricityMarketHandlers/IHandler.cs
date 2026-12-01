using NRCC.Main.Models;

namespace NRCC.ElectricalMarket.ElectricityMarketHandlers
{
    public interface IHandler
    {
        ResponseState Validate();
        ResponseState Perform();
    };

    public interface IHandler<TResponse>
        where TResponse : ResponseState
    {
        TResponse Validate();
        TResponse Perform();
    };
}
