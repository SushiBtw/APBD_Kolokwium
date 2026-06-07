using APBD_Kolokwium.DTOs;
using APBD_Kolokwium.Exceptions;
using APBD_Kolokwium.Services;
using Microsoft.AspNetCore.Mvc;

namespace APBD_Kolokwium.Controllers;

[ApiController]
[Route("api/washing-machines")]
public class WashingMachinesController : ControllerBase
{
    private readonly IDbService _dbService;

    public WashingMachinesController(IDbService dbService)
    {
        _dbService = dbService;
    }

    // POST /api/washing-machines
    [HttpPost]
    public async Task<IActionResult> CreateWashingMachine(CreateWashingMachineDto dto)
    {
        try
        {
            var result = await _dbService.CreateWashingMachineAsync(dto);
            return Created($"/api/washing-machines/{result.WashingMachineId}", result);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
        catch (ConflictException e)
        {
            return Conflict(e.Message);
        }
    }
}