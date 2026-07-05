namespace FuelStation.Central;

public class FuelStatusDto
{
    public string StationId { get; set; } = string.Empty;
    public string StationName { get; set; } = string.Empty;
    public double CurrentFuelLiters { get; set; }
    public double MaxCapacityLiters { get; set; }
    
    // Deponun doluluk yüzdesini hesaplayan küçük bir yardımcı property
    public double FillPercentage => (CurrentFuelLiters / MaxCapacityLiters) * 100;
}