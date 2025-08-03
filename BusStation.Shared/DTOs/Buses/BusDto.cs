namespace BusStation.Shared.DTOs.Buses;

public sealed record BusDto(
    Guid id,
    string Model,
    string LicensePlate,
    int SeatCount)
{
    public string FormattedInfo => $"{Model} ({LicensePlate})";

    public bool IsValid => !string.IsNullOrEmpty(Model);
}