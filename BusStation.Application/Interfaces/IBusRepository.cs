using BusStation.Core.Entities;
using Microsoft.EntityFrameworkCore;
namespace BusStation.Application.Interfaces;

public interface IBusRepository
{
    Task<Bus?> GetByIdAsync(Guid id);
    Task<List<Bus>> GetAllAsync();
    Task AddAsync(Bus bus);
    Task UpdateAsync(Bus bus);
    Task DeleteAsync(Bus bus);
}