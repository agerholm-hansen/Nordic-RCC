using NRCC.ElectricalMarket.ElectricityMarketHandlers;
using NRCC.Main.Models;

namespace NRCC.Main.Services
{
    public interface IElectricityMarketDirector
    {
        /// <summary>
        /// Execution flow of the code to validate, perform handler specific data management and generating result
        /// </summary>
        /// <param name="handler">IHandler related class</param>
        /// <returns>State of execution</returns>
        ResponseState Execute(IHandler handler);

        /// <summary>
        /// Execution flow of the code to validate, perform handler specific data management and generating result
        /// </summary>
        /// <param name="handler">IHandler related class</param>
        /// <returns>State of execution and resultig data</returns>
        TResponse Execute<TResponse>(IHandler<TResponse> handler) where TResponse : ResponseState;
    }
}
