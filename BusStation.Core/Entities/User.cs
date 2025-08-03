using BusStation.Core.Enums;

namespace BusStation.Core.Entities;

public class User : Entity
{
    public string Name { get; set; }
    public string Surname { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public UserRole Role { get; set; }
    
    public ICollection<Ticket> Tickets { get; set; }
}