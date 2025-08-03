using BusStation.Shared.DTOs.Buses;

namespace BusStation.Application.Interfaces;

public interface IBusService
{
    Task<BusDto?> GetBusByIdAsync(Guid id);

    Task<List<BusDto>> GetAllBusesAsync();

    Task<BusDto> CreateBusAsync(CreateBusDto createBusDto);

    Task<bool> UpdateBusAsync(Guid id, UpdateBusDto updateBusDto);

    Task<bool> DeleteAsync(Guid id);
}