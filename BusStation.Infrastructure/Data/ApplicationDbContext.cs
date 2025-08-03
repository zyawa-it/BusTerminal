using BusStation.Application.Interfaces;
using BusStation.Core.Entities;
using BusStation.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace BusStation.Infrastructure.Data;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Bus> Buses { get; set; }
    public DbSet<Route> Routes { get; set; }
    public DbSet<Ticket> Tickets { get; set; }
    public DbSet<Trip> Trips { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresEnum<UserRole>();
        
        // Конфигурация Trip
        modelBuilder.Entity<Trip>(trip =>
        {
            trip.HasOne(t => t.Bus)
                .WithMany(b => b.Trips)
                .HasForeignKey(t => t.BusId)
                .OnDelete(DeleteBehavior.Restrict);
            
            trip.HasOne(t => t.Route)
                .WithMany(r => r.Trips)
                .HasForeignKey(t => t.RouteId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Конфигурация Ticket
        modelBuilder.Entity<Ticket>(ticket =>
        {
            ticket.HasOne(t => t.Trip)
                .WithMany(tr => tr.Tickets)
                .HasForeignKey(t => t.TripId)
                .OnDelete(DeleteBehavior.Cascade);
            ticket.HasOne(t => t.User)
                .WithMany(u => u.Tickets)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.SetNull); // Если пользователь удалён, билет остаётся
        });
        
        // Дополнительные настройки Bus
        modelBuilder.Entity<Bus>(bus =>
        {
            bus.Property(b => b.LicensePlate)
                .HasMaxLength(20)
                .IsRequired();
                
            bus.HasIndex(b => b.LicensePlate)
                .IsUnique();
        });

        // Дополнительные настройки User
        modelBuilder.Entity<User>(user =>
        {
            user.Property(u => u.Email)
                .HasMaxLength(255)
                .IsRequired();
                
            user.HasIndex(u => u.Email)
                .IsUnique();

            // Настройка enum свойства Role
            user.Property(u => u.Role)
                .HasConversion<string>()  // Хранится как текст в БД
                .HasMaxLength(20);
        });
        
        
    }
}