namespace BusStation.Core.Entities;

public class Route : Entity
{
    public string Name { get; set; }
    public string DeparturePoint { get; set; }
    public string ArrivalPoint { get; set; }
    public decimal BasePrice { get; set; }
}