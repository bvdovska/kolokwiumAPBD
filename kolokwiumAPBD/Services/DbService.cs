using kolokwiumAPBD.Data;
using kolokwiumAPBD.DTOs;
using kolokwiumAPBD.Entities;
using Microsoft.EntityFrameworkCore;

namespace kolokwiumAPBD.Services;

public class DbService : IDbService
{
    private readonly AppDbContext _context;

    public DbService(AppDbContext context)
    {
        _context = context;
    }
    
    public async Task<IEnumerable<GuestResponseDto>> GetGuestsAsync(string? lastName)
    {
        var query = _context.Guests
            .Include(g => g.Bookings)
                .ThenInclude(b => b.Room)
            .Include(g => g.Bookings)
                .ThenInclude(b => b.BookingServices)
                    .ThenInclude(bs => bs.Service)
            .AsSplitQuery()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(lastName))
        {
            query = query.Where(g => g.LastName.StartsWith(lastName));
        }

        var guests = await query.ToListAsync();

        return guests.Select(g => new GuestResponseDto
        {
            GuestId = g.GuestId,
            FirstName = g.FirstName,
            LastName = g.LastName,
            Email = g.Email,
            Phone = g.Phone,
            Bookings = g.Bookings.Select(b => new BookingResponseDto
            {
                BookingId = b.BookingId,
                CheckIn = b.CheckIn,
                CheckOut = b.CheckOut,
                RoomNumber = b.Room.RoomNumber,
                BookingServices = b.BookingServices.Select(bs => new BookingServiceResponseDto
                {
                    ServiceDate = bs.ServiceDate,
                    Name = bs.Service.Name,
                    Price = bs.Service.Price
                }).ToList()
            }).ToList()
        });
    }

    public async Task<(bool IsSuccess, string? ErrorMessage)> CreateGuestWithBookingAsync(CreateGuestRequestDto dto)
    {
        if (dto.Booking.CheckIn > dto.Booking.CheckOut)
        {
            return (false, "Data zameldowania nie może być późniejsza niż data wymeldowania.");
        }
        
        var roomExists = await _context.Rooms.AnyAsync(r => r.RoomId == dto.Booking.RoomId);
        if (!roomExists)
        {
            return (false, $"Pokój o ID {dto.Booking.RoomId} nie istnieje w bazie danych.");
        }
        
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var newGuest = new Guest
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone
            };

            _context.Guests.Add(newGuest);
            await _context.SaveChangesAsync();

            var newBooking = new Booking
            {
                GuestId = newGuest.GuestId,
                RoomId = dto.Booking.RoomId,
                CheckIn = dto.Booking.CheckIn,
                CheckOut = dto.Booking.CheckOut
            };

            _context.Bookings.Add(newBooking);
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();
            return (true, null);
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
