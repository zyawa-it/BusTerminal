namespace BusStation.Core.Entities;

public class Trip : Entity
{
    public DateTime DepartureTime { get; set; }
    public DateTime ArrivalTime { get; set; }
    
    public Guid BusId { get; set; }
    public Bus Bus { get; set; }
    
    public Guid RouteId { get; set; }
    public Route Route { get; set; }
    
    public ICollection<Ticket> Tickets { get; set; }
}