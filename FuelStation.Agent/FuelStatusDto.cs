namespace FuelStation.Agent;

public class FuelStatusDto
{
    public string StationId { get; set; } = string.Empty;
    public string StationName { get; set; } = string.Empty;
    public double CurrentFuelLiters { get; set; }
    public double MaxCapacityLiters { get; set; }
    public double FillPercentage => (CurrentFuelLiters / MaxCapacityLiters) * 100;
}