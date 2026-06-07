namespace kolokwiumAPBD.Entities;

public class BookingService
{
    public int BookingId { get; set; }
    public int ServiceId { get; set; }
    public DateTime ServiceDate { get; set; }

    public Booking Booking { get; set; } = null!;
    public Service Service { get; set; } = null!;
}