using System.Text.Json;
using Microsoft.Extensions.Configuration;
using NRCC.Storage.Models;

namespace NRCC.Storage.Services
{
    public interface IMasterdataService
    {
        MasterdataConfig? GetMasterdata();
    }

    public class MasterdataService() : IMasterdataService
    {
        public MasterdataConfig? GetMasterdata()
        {
            var basePath = Directory.GetCurrentDirectory();
            var configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.Development.json", optional: true)
                .Build();

            var masterData = configuration.GetSection("Masterdata");

            if (masterData?.Value == null)
            {
                configuration = new ConfigurationBuilder()
                    .SetBasePath(basePath)
                    .AddJsonFile("appsettings.json")
                    .Build();

                masterData = configuration
                    .GetSection("Masterdata");
            }

            if (masterData.Value == null) return null;
            return JsonSerializer.Deserialize<MasterdataConfig>(masterData.Value);
        }
    }
}
