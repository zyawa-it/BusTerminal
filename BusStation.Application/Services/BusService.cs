using AutoMapper;
using BusStation.Application.Interfaces;
using BusStation.Core.Entities;
using BusStation.Shared.DTOs.Buses;

namespace BusStation.Application.Services;

public class BusService(IBusRepository _busRepository, IMapper mapper) : IBusService
{
    private readonly IBusRepository _repository = _busRepository;
    private readonly IMapper _mapper = mapper;

    public async Task<BusDto?> GetBusByIdAsync(Guid id)
        => _mapper.Map<BusDto>(await _busRepository.GetByIdAsync(id));

    public async Task<List<BusDto>> GetAllBusesAsync()
        => _mapper.Map<List<BusDto>>(await _busRepository.GetAllAsync());

    public async Task<BusDto> CreateBusAsync(CreateBusDto createBusDto)
    {
        var bus = _mapper.Map<Bus>(createBusDto);
        bus.Id = Guid.NewGuid();

        await _busRepository.AddAsync(bus);
        return _mapper.Map<BusDto>(bus);
    }

    public async Task<bool> UpdateBusAsync(Guid id, UpdateBusDto updateBusDto)
    {
        var busToUpdate = await _busRepository.GetByIdAsync(id);
        if (busToUpdate == null) { return false; }

        _mapper.Map(updateBusDto, busToUpdate);
        await _busRepository.UpdateAsync(busToUpdate);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var busToDelete = await _busRepository.GetByIdAsync(id);
        if (busToDelete == null) { return false; }

        await _busRepository.DeleteAsync(busToDelete);
        return true;
    }
}