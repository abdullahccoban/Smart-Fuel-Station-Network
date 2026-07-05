using FuelStation.Central;

var builder = WebApplication.CreateBuilder(args);

// 1. SignalR servisini IoC Container'a ekle
builder.Services.AddSignalR();

var app = builder.Build();

app.MapGet("/", () => "Fuel Station Central API is Running...");

// 2. Hub rotasını eşle (İstasyonlar bu URL'e bağlanacak)
app.MapHub<FuelHub>("/fuelHub");

app.Run();
