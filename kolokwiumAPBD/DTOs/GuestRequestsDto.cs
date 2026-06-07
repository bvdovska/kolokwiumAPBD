using System.ComponentModel.DataAnnotations;

namespace kolokwiumAPBD.DTOs;

public class CreateGuestRequestDto
{
    [Required] [MaxLength(50)] 
    public string FirstName { get; set; } = string.Empty;
    [Required] [MaxLength(100)] 
    public string LastName { get; set; } = string.Empty;
    [Required] [EmailAddress] [MaxLength(100)] 
    public string Email { get; set; } = string.Empty;
    [Required] [MaxLength(9)] 
    public string Phone { get; set; } = string.Empty;
    [Required] 
    public CreateBookingRequestDto Booking { get; set; } = null!;
}

public class CreateBookingRequestDto
{
    [Required] 
    public int RoomId { get; set; }
    [Required] 
    public DateTime CheckIn { get; set; }
    [Required] 
    public DateTime CheckOut { get; set; }
}