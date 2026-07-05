using Microsoft.AspNetCore.SignalR;

namespace FuelStation.Central;

public class FuelHub : Hub
{
    private readonly ILogger<FuelHub> _logger;

    public FuelHub(ILogger<FuelHub> logger)
    {
        _logger = logger;
    }
    
    // İstasyon API'leri arka plandan bu metodu tetikleyecek (invoke)
    public async Task SendStationStatus(FuelStatusDto status)
    {
        _logger.LogInformation("📢 [{Time}] {Station} istasyonundan veri geldi! Güncel Yakıt: {Fuel}L (%{Percent:F1})", 
            DateTime.Now.ToString("HH:mm:ss"), 
            status.StationName, 
            status.CurrentFuelLiters, 
            status.FillPercentage);
        
        // KRİTİK SEVİYE KONTROLÜ: 
        // Eğer bir istasyonun yakıtı %20'nin altına düşerse, Merkez API kendi iç mantığında alarm üretsin
        if (status.FillPercentage <= 20)
        {
            _logger.LogWarning("🚨🚨 ACİL DURUM: {Station} istasyonunda yakıt kritik seviyede! Tanker yönlendiriliyor...", status.StationName);
            
            // İleride buraya tanker servisini tetikleyen kodlar gelebilir.
        }
        
        // İsteğe bağlı: Merkez bu veriyi aldıktan sonra, bağlı olan diğer tüm arka plan servislerine de yayınlayabilir
        await Clients.Others.SendAsync("ReceiveCentralNotification", $"{status.StationName} verisi güncellendi.");
    }
    
    // Bir istasyon bağlandığında tetiklenir
    public override Task OnConnectedAsync()
    {
        _logger.LogInformation("🔗 Yeni bir istasyon (Agent) bağlandı. Bağlantı ID: {ConnectionId}", Context.ConnectionId);
        return base.OnConnectedAsync();
    }
    
    // Bir istasyonun bağlantısı koptuğunda tetiklenir
    public override Task OnDisconnectedAsync(Exception? exception)
    {
        _logger.LogWarning("❌ Bir istasyonun bağlantısı koptu. Bağlantı ID: {ConnectionId}", Context.ConnectionId);
        return base.OnDisconnectedAsync(exception);
    }
}