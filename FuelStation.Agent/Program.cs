using FuelStation.Agent;

var builder = WebApplication.CreateBuilder(args);

// Yazdığımız simülatör worker'ını arka plan servisi olarak ekliyoruz
builder.Services.AddHostedService<FuelSimulatorWorker>();

var app = builder.Build();

app.MapGet("/", () => "Fuel Station Agent is Running...");

app.Run();
