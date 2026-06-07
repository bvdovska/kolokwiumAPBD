using kolokwiumAPBD.DTOs;

namespace kolokwiumAPBD.Services;

public interface IDbService
{
    Task<IEnumerable<GuestResponseDto>> GetGuestsAsync(string? lastName);
    Task<(bool IsSuccess, string? ErrorMessage)> CreateGuestWithBookingAsync(CreateGuestRequestDto dto);
}