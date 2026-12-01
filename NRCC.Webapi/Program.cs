using System.Reflection;
using Microsoft.Extensions.Caching.Memory;
using nrcc.main.Services;
using nrcc.storage;
using nrcc.storage.Services;
using NRCC.Main.Mappers;
using NRCC.Storage.Services;

var builder = WebApplication.CreateBuilder(args);

#region dependency injection

builder.Services.AddSingleton<IMemoryCacheWrapper, MemoryCacheWrapper>();
builder.Services.AddSingleton<IMasterdataService, MasterdataService>();
builder.Services.AddScoped<IBiddingZoneStateMapper, BiddingZoneStateMapper>();
builder.Services.AddScoped<IMemoryStorageService, MemoryStorageService>();
builder.Services.AddScoped<IElectricityMarketService, ElectricityMarketService>();
builder.Services.AddScoped<IElectricityMarketDirector, ElectricityMarketDirector>();

#endregion dependency injection

builder.Services.AddControllers();
// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // Add controller summaries into Swagger documentation
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath, true);
});
builder.Services.AddMemoryCache();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
