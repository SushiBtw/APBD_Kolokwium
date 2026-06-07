using APBD_Kolokwium.Exceptions;
using APBD_Kolokwium.Services;
using Microsoft.AspNetCore.Mvc;

namespace APBD_Kolokwium.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly IDbService _dbService;

    public CustomersController(IDbService dbService)
    {
        _dbService = dbService;
    }

    // GET /api/customers/{id:int}/purchases
    [HttpGet("{id:int}/purchases")]
    public async Task<IActionResult> GetCustomerPurchases(int id)
    {
        try
        {
            var result = await _dbService.GetCustomerPurchasesAsync(id);
            return Ok(result);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
}