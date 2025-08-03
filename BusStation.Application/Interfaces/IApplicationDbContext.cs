using BusStation.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace BusStation.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Bus> Buses { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}