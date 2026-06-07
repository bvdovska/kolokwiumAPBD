using Microsoft.EntityFrameworkCore;
using kolokwiumAPBD.Entities;

namespace kolokwiumAPBD.Data;

public class AppDbContext:DbContext
{ 
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    
    public DbSet<Guest> Guests { get; set; }
    public DbSet<Room> Rooms { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<BookingService> BookingServices { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Guest>(entity =>
        {
            entity.HasKey(e => e.GuestId);
            entity.Property(e => e.FirstName).HasMaxLength(50).IsRequired();
            entity.Property(e => e.LastName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Phone).HasMaxLength(9).IsRequired();
        });
        
        modelBuilder.Entity<Room>(entity =>
        {
            entity.HasKey(e => e.RoomId);
            entity.Property(e => e.Type).HasMaxLength(100).IsRequired();
            entity.Property(e => e.PricePerNight).HasColumnType("decimal(10,2)").IsRequired();
            entity.Property(e => e.Status).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(e => e.BookingId);
            entity.Property(e => e.CheckIn).HasColumnType("date").IsRequired();
            entity.Property(e => e.CheckOut).HasColumnType("date").IsRequired();

            entity.HasOne(d => d.Guest)
                .WithMany(p => p.Bookings)
                .HasForeignKey(d => d.GuestId);

            entity.HasOne(d => d.Room)
                .WithMany(p => p.Bookings)
                .HasForeignKey(d => d.RoomId);
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(e => e.ServiceId);
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Price).HasColumnType("decimal(10,2)").IsRequired();
            entity.Property(e => e.Description).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<BookingService>(entity =>
        {
            entity.ToTable("Booking_Services");
            entity.HasKey(e => new { e.BookingId, e.ServiceId });
            entity.Property(e => e.ServiceDate).HasColumnType("date").IsRequired();

            entity.HasOne(d => d.Booking)
                .WithMany(p => p.BookingServices)
                .HasForeignKey(d => d.BookingId);

            entity.HasOne(d => d.Service)
                .WithMany(p => p.BookingServices)
                .HasForeignKey(d => d.ServiceId);
        });
    }
}