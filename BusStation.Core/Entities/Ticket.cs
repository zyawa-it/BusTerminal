namespace BusStation.Core.Entities;

public class Ticket : Entity
{
    public string PassengerName { get; set; }
    public int SeatNumber { get; set; }
    public DateTime PurchaseDate { get; set; }
    
    public Guid TripId { get; set; }
    public Guid? UserId { get; set; }
    
    public Trip Trip { get; set; }
    public User? User { get; set; }
}