namespace kolokwiumAPBD.DTOs;

public class GuestResponseDto
{
    public int GuestId { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public List<BookingResponseDto> Bookings { get; set; } = new();
}

public class BookingResponseDto
{
    public int BookingId { get; set; }
    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }
    public int RoomNumber { get; set; }
    public List<BookingServiceResponseDto> BookingServices { get; set; } = new();
}

public class BookingServiceResponseDto
{
    public DateTime ServiceDate { get; set; }
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
}