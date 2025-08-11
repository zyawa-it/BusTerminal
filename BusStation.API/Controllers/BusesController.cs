using BusStation.Application.Interfaces;
using BusStation.Core.Entities;
using BusStation.Shared.DTOs.Buses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BusStation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BusesController(IBusService busService) : ControllerBase
{
    private readonly IBusService _busService = busService;

    [HttpGet]
    public async Task<ActionResult<List<BusDto>>> GetAll()
    {
        return Ok(await _busService.GetAllBusesAsync());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BusDto>> GetById(Guid id)
    {
        var bus = await _busService.GetBusByIdAsync(id);
        return bus == null ? NotFound() : Ok(bus);
    }

    [HttpPost]
    public async Task<ActionResult<BusDto>> Create(CreateBusDto createBusDto)
    {
        var newBus = await _busService.CreateBusAsync(createBusDto);
        return CreatedAtAction(nameof(GetById), new { id = newBus.id }, newBus);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult> Update(Guid id, UpdateBusDto updateBusDto)
    {
        var success = await _busService.UpdateBusAsync(id, updateBusDto);
        return success ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var success = await _busService.DeleteAsync(id);
        return success ? NoContent() : NotFound();
    }
}