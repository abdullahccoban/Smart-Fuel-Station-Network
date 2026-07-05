using Microsoft.AspNetCore.SignalR.Client;

namespace FuelStation.Agent;

public class FuelSimulatorWorker : BackgroundService
{
    private readonly ILogger<FuelSimulatorWorker> _logger;
    private HubConnection? _hubConnection;
    
    // Test amaçlı bu istasyonun başlangıç yakıt değerleri
    private double _currentFuel = 10000; // 10 Bin Litre ile başlasın
    private const double MaxCapacity = 10000;
    private readonly string _stationId = Guid.NewGuid().ToString()[..8]; // Kısa bir ID
    private readonly string _stationName = "İstanbul-Kadıköy İstasyonu";
    
    public FuelSimulatorWorker(ILogger<FuelSimulatorWorker> logger)
    {
        _logger = logger;
    }
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("🚀 İstasyon Simülatörü Başlatıldı. Merkez API'ye bağlanılıyor...");

        // 1. ADIM: Merkez API'deki SignalR Hub'ına bağlantı inşa ediyoruz (C# İstemcisi)
        _hubConnection = new HubConnectionBuilder()
            .WithUrl("http://localhost:5001/fuelHub") // Merkez API'nin adresi
            .WithAutomaticReconnect() // Bağlantı koparsa SignalR arkada otomatik yeniden bağlansın!
            .Build();
        
        // 2. ADIM: Bağlantıyı gerçekten başlatıyoruz
        try
        {
            await _hubConnection.StartAsync(stoppingToken);
            _logger.LogInformation("🔗 Merkez API ile gizli tünel (Soket) başarıyla kuruldu!");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Merkez API'ye bağlanırken ilk aşamada hata oluştu! Ama worker çalışmaya devam edecek...");
        }
        
        // 3. ADIM: Sonsuz Döngü - 4 saniyede bir yakıt tüketimi simüle et ve Merkeze gönder
        while (!stoppingToken.IsCancellationRequested)
        {
            // Her 4 saniyede bir rastgele 600-1200 litre arası yakıt satışı olsun (depo azalsın)
            var soldFuel = new Random().Next(600, 1200);
            _currentFuel -= soldFuel;

            if (_currentFuel < 0) _currentFuel = 0; // Depo eksiye düşmesin

            // Gönderilecek güncel veri paketini hazırla
            var statusUpdate = new FuelStatusDto
            {
                StationId = _stationId,
                StationName = _stationName,
                CurrentFuelLiters = _currentFuel,
                MaxCapacityLiters = MaxCapacity
            };
            
            // 4. ADIM: Eğer tünel açıksa veriyi Merkeze HTTP POST olmadan fırlat!
            if (_hubConnection is { State: HubConnectionState.Connected })
            {
                try
                {
                    // Merkez API'deki "SendStationStatus" isimli C# metodunu doğrudan tetikliyoruz!
                    await _hubConnection.InvokeAsync("SendStationStatus", statusUpdate, stoppingToken);
                    _logger.LogInformation("📤 Güncel depo durumu Merkez'e başarıyla fırlatıldı. Kalan: {Fuel}L", _currentFuel);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Veri gönderilirken bir hata oluştu.");
                }
            }
            else
            {
                _logger.LogWarning("⚠️ Merkez ile bağlantı şu an açık değil (State: {State}). Veri gönderilemedi.", _hubConnection?.State);
            }

            // Eğer depo tamamen bittiyse testi sonlandır veya tekrar doldur
            if (_currentFuel <= 0)
            {
                _logger.LogInformation("🔄 Depo tamamen boşaldı! Test için depo yeniden dolduruluyor (10.000L)...");
                _currentFuel = MaxCapacity;
            }

            // 4 saniye bekle ve döngüyü tekrarla
            await Task.Delay(TimeSpan.FromSeconds(4), stoppingToken);
        }
    }
    
    // Worker kapandığında bağlantıyı kibarca kapat
    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_hubConnection != null)
        {
            await _hubConnection.StopAsync(cancellationToken);
            await _hubConnection.DisposeAsync();
        }
        await base.StopAsync(cancellationToken);
    }
}