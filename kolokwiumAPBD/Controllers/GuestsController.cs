using kolokwiumAPBD.DTOs;
using kolokwiumAPBD.Services;
using Microsoft.AspNetCore.Mvc;

namespace kolokwiumAPBD.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GuestsController : ControllerBase
{
    private readonly IDbService _guestService;

    public GuestsController(IDbService guestService)
    {
        _guestService = guestService;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetGuests([FromQuery] string? lastName)
    {
        var result = await _guestService.GetGuestsAsync(lastName);
        return Ok(result);
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateGuest([FromBody] CreateGuestRequestDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var (isSuccess, errorMessage) = await _guestService.CreateGuestWithBookingAsync(dto);

        if (!isSuccess)
        {
            return BadRequest(new { message = errorMessage });
        }

        return StatusCode(201, new { message = "Gość oraz rezerwacja zostały pomyślnie dodane." });
    }
}