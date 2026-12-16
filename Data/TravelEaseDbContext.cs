using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TravelEase.Models;

namespace TravelEase.Data;

public class TravelEaseDbContext(DbContextOptions<TravelEaseDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Trip> Trips => Set<Trip>();
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // PostgreSQL "timestamp with time zone" requires UTC values. Form posts arrive as
        // DateTimeKind.Unspecified, so normalise every DateTime to UTC on the way in and out.
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        configurationBuilder.Properties<DateTime?>().HaveConversion<NullableUtcDateTimeConverter>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(e =>
        {
            e.ToTable("Customers");
            e.HasKey(c => c.Id);
            e.Property(c => c.FirstName).HasMaxLength(60).IsRequired();
            e.Property(c => c.LastName).HasMaxLength(60).IsRequired();
            e.Property(c => c.Email).HasMaxLength(150).IsRequired();
            e.Property(c => c.Phone).HasMaxLength(25).IsRequired();
            e.Property(c => c.City).HasMaxLength(80);
            e.Property(c => c.Country).HasMaxLength(80);
            e.HasIndex(c => c.Email).IsUnique();
            e.HasIndex(c => new { c.LastName, c.FirstName });
            e.Ignore(c => c.FullName);
            e.Ignore(c => c.Initials);
        });

        modelBuilder.Entity<Trip>(e =>
        {
            e.ToTable("Trips", t =>
            {
                t.HasCheckConstraint("CK_Trips_Seats", "\"AvailableSeats\" >= 0 AND \"AvailableSeats\" <= \"TotalSeats\"");
                t.HasCheckConstraint("CK_Trips_Dates", "\"ArrivalDate\" > \"DepartureDate\"");
                t.HasCheckConstraint("CK_Trips_Price", "\"TicketPrice\" >= 0");
            });
            e.HasKey(t => t.Id);
            e.Property(t => t.TripCode).HasMaxLength(20).IsRequired();
            e.Property(t => t.Source).HasMaxLength(80).IsRequired();
            e.Property(t => t.Destination).HasMaxLength(80).IsRequired();
            e.Property(t => t.Operator).HasMaxLength(80);
            e.Property(t => t.Description).HasMaxLength(500);
            e.Property(t => t.TicketPrice).HasPrecision(12, 2);
            e.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(t => t.TransportType).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(t => t.TripCode).IsUnique();
            e.HasIndex(t => t.DepartureDate);
            e.HasIndex(t => t.Status);
            e.Ignore(t => t.Route);
            e.Ignore(t => t.BookedSeats);
            e.Ignore(t => t.Duration);
            e.Ignore(t => t.OccupancyPercent);
            e.Ignore(t => t.IsBookable);
        });

        modelBuilder.Entity<Booking>(e =>
        {
            e.ToTable("Bookings", t =>
            {
                t.HasCheckConstraint("CK_Bookings_Passengers", "\"Passengers\" BETWEEN 1 AND 20");
            });
            e.HasKey(b => b.Id);
            e.Property(b => b.BookingReference).HasMaxLength(20).IsRequired();
            e.Property(b => b.UnitPrice).HasPrecision(12, 2);
            e.Property(b => b.TotalPrice).HasPrecision(12, 2);
            e.Property(b => b.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(b => b.CancellationReason).HasMaxLength(300);
            e.Property(b => b.Notes).HasMaxLength(500);
            e.HasIndex(b => b.BookingReference).IsUnique();
            e.HasIndex(b => b.Status);
            e.HasIndex(b => b.BookingDate);

            // Restrict: a customer or trip with bookings cannot be deleted (protects booking history).
            e.HasOne(b => b.Customer)
                .WithMany(c => c.Bookings)
                .HasForeignKey(b => b.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(b => b.Trip)
                .WithMany(t => t.Bookings)
                .HasForeignKey(b => b.TripId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}

public sealed class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    v => ToUtc(v),
    v => DateTime.SpecifyKind(v, DateTimeKind.Utc))
{
    internal static DateTime ToUtc(DateTime v) => v.Kind switch
    {
        DateTimeKind.Utc => v,
        DateTimeKind.Local => v.ToUniversalTime(),
        _ => DateTime.SpecifyKind(v, DateTimeKind.Utc)
    };
}

public sealed class NullableUtcDateTimeConverter() : ValueConverter<DateTime?, DateTime?>(
    v => v.HasValue ? UtcDateTimeConverter.ToUtc(v.Value) : v,
    v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v);
