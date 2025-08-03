using BusStation.Application.Interfaces;
using BusStation.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace BusStation.Infrastructure.Repositories;

public class BusRepository(IApplicationDbContext context) : IBusRepository
{
    private readonly IApplicationDbContext _context = context;

    public async Task<Bus?> GetByIdAsync(Guid id)
        => await _context.Buses.FindAsync(id);

    public async Task<List<Bus>> GetAllAsync()
        => await _context.Buses.AsNoTracking().ToListAsync();

    public async Task AddAsync(Bus bus)
    {
        await _context.Buses.AddAsync(bus);
        await _context.SaveChangesAsync(CancellationToken.None);
    }

    public async Task UpdateAsync(Bus bus)
    {
        _context.Buses.Update(bus);
        await _context.SaveChangesAsync(CancellationToken.None);
    }

    public async Task DeleteAsync(Bus bus)
    {
        _context.Buses.Remove(bus);
        await _context.SaveChangesAsync(CancellationToken.None);
    }
}