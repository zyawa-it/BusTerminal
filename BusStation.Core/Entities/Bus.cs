namespace BusStation.Core.Entities;

public class Bus : Entity
{
    public string Model { get; set; }
    public string LicensePlate { get; set; }
    public int SeatCount { get; set; }

    public ICollection<Trip> Trips { get; set; }
}