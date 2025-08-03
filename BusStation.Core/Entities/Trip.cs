namespace BusStation.Core.Entities;

public class Trip
{
    public DateTime DepartureTime { get; set; }
    public DateTime ArrivalTime { get; set; }
    public Guid BusId { get; set; }
    public Guid RouteId { get; set; }
}