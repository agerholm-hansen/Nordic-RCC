using NRCC.Storage.Models;

namespace NRCC.Storage.Services
{
    public interface IMasterdataService
    {
        MasterdataConfig? GetMasterdata();
    }
}
