using Microsoft.EntityFrameworkCore;
using TravelEase.Models;
using TravelEase.Services;

namespace TravelEase.Data;

/// <summary>
/// Inserts realistic sample customers, trips and bookings the first time the application starts
/// against an empty database. It is idempotent: if any customer exists, nothing is inserted.
/// A fixed random seed keeps the generated data identical across runs and containers.
/// </summary>
public sealed class SampleDataSeeder(TravelEaseDbContext db, ILogger<SampleDataSeeder> logger)
{
    private static readonly (string First, string Last, string City, string Country, string Phone)[] People =
    {
        ("Aarav", "Sharma", "Mumbai", "India", "+91 98200 14523"),
        ("Priya", "Iyer", "Chennai", "India", "+91 98410 22871"),
        ("Rohan", "Mehta", "Ahmedabad", "India", "+91 99250 63410"),
        ("Ananya", "Reddy", "Hyderabad", "India", "+91 90000 71284"),
        ("Vikram", "Singh", "New Delhi", "India", "+91 98110 45629"),
        ("Sneha", "Kulkarni", "Pune", "India", "+91 98220 39017"),
        ("Arjun", "Nair", "Kochi", "India", "+91 94470 18263"),
        ("Isha", "Kapoor", "Chandigarh", "India", "+91 98150 27740"),
        ("Kabir", "Malhotra", "Gurugram", "India", "+91 98100 66218"),
        ("Meera", "Desai", "Surat", "India", "+91 97240 51196"),
        ("Aditya", "Joshi", "Jaipur", "India", "+91 94140 30875"),
        ("Diya", "Banerjee", "Kolkata", "India", "+91 98300 42167"),
        ("Rahul", "Verma", "Lucknow", "India", "+91 94150 77302"),
        ("Neha", "Gupta", "Bengaluru", "India", "+91 98450 16698"),
        ("Siddharth", "Rao", "Mangaluru", "India", "+91 94480 52231"),
        ("Pooja", "Patel", "Vadodara", "India", "+91 98250 84410"),
        ("Karan", "Chopra", "Amritsar", "India", "+91 98140 26355"),
        ("Tanvi", "Shetty", "Mumbai", "India", "+91 98190 60542"),
        ("Nikhil", "Agarwal", "Indore", "India", "+91 98260 11897"),
        ("Riya", "Fernandes", "Goa", "India", "+91 98230 47128"),
        ("Omar", "Al Farsi", "Dubai", "United Arab Emirates", "+971 50 412 7789"),
        ("Fatima", "Hassan", "Abu Dhabi", "United Arab Emirates", "+971 55 238 1044"),
        ("James", "Whitaker", "London", "United Kingdom", "+44 7700 900412"),
        ("Charlotte", "Evans", "Manchester", "United Kingdom", "+44 7700 900877"),
        ("Liam", "O'Connor", "Dublin", "Ireland", "+353 85 123 4471"),
        ("Sophie", "Martin", "Paris", "France", "+33 6 12 45 78 90"),
        ("Lukas", "Schneider", "Munich", "Germany", "+49 151 2345 6789"),
        ("Emma", "Johansson", "Stockholm", "Sweden", "+46 70 123 45 67"),
        ("Daniel", "Tan", "Singapore", "Singapore", "+65 9123 4567"),
        ("Mei", "Lin", "Kuala Lumpur", "Malaysia", "+60 12 345 6789"),
        ("Hiroshi", "Tanaka", "Tokyo", "Japan", "+81 90 1234 5678"),
        ("Olivia", "Brown", "Sydney", "Australia", "+61 412 345 678"),
        ("Noah", "Williams", "Toronto", "Canada", "+1 416 555 0193"),
        ("Ava", "Miller", "New York", "United States", "+1 212 555 0147"),
        ("Ethan", "Davis", "San Francisco", "United States", "+1 415 555 0162"),
        ("Zara", "Khan", "Hyderabad", "India", "+91 99490 33812"),
        ("Yash", "Thakur", "Shimla", "India", "+91 94180 56620"),
        ("Kavya", "Menon", "Thiruvananthapuram", "India", "+91 94460 72915"),
        ("Dev", "Bhatt", "Rajkot", "India", "+91 98240 18834"),
        ("Aisha", "Siddiqui", "Bhopal", "India", "+91 98930 64417"),
    };

    private sealed record Route(string Source, string Destination, TransportType Transport, string Operator, decimal BasePrice, double Hours);

    private static readonly Route[] Routes =
    {
        new("Mumbai", "Dubai", TransportType.Flight, "Emirates", 18_500, 3.2),
        new("New Delhi", "London", TransportType.Flight, "British Airways", 54_000, 9.5),
        new("Bengaluru", "Singapore", TransportType.Flight, "Singapore Airlines", 24_000, 4.4),
        new("Chennai", "Kuala Lumpur", TransportType.Flight, "Malaysia Airlines", 15_800, 4.0),
        new("Mumbai", "Goa", TransportType.Flight, "IndiGo", 4_200, 1.2),
        new("Kolkata", "Bangkok", TransportType.Flight, "Thai Airways", 13_500, 2.6),
        new("Hyderabad", "Paris", TransportType.Flight, "Air France", 61_000, 10.5),
        new("New Delhi", "Tokyo", TransportType.Flight, "Japan Airlines", 58_500, 8.0),
        new("Mumbai", "New York", TransportType.Flight, "Air India", 89_000, 16.0),
        new("Ahmedabad", "Abu Dhabi", TransportType.Flight, "Etihad Airways", 16_900, 3.0),
        new("New Delhi", "Jaipur", TransportType.Train, "Vande Bharat Express", 1_650, 4.5),
        new("Mumbai", "Pune", TransportType.Train, "Deccan Queen", 850, 3.2),
        new("Chennai", "Bengaluru", TransportType.Train, "Shatabdi Express", 1_250, 5.0),
        new("New Delhi", "Varanasi", TransportType.Train, "Vande Bharat Express", 2_400, 8.0),
        new("Bengaluru", "Mysuru", TransportType.Bus, "KSRTC Airavat", 650, 3.5),
        new("Pune", "Mahabaleshwar", TransportType.Bus, "Neeta Volvo", 900, 3.5),
        new("Manali", "Leh", TransportType.Bus, "HPTDC Deluxe", 3_200, 14.0),
        new("Mumbai", "Lakshadweep", TransportType.Cruise, "Cordelia Cruises", 42_000, 40.0),
        new("Singapore", "Phuket", TransportType.Cruise, "Royal Caribbean", 68_000, 72.0),
        new("Kochi", "Maldives", TransportType.Cruise, "Cordelia Cruises", 55_000, 48.0),
    };

    private static string CodePrefix(TransportType t) => t switch
    {
        TransportType.Flight => "FL",
        TransportType.Train => "TR",
        TransportType.Bus => "BS",
        TransportType.Cruise => "CR",
        _ => "XX"
    };

    private static int SeatsFor(TransportType t) => t switch
    {
        TransportType.Flight => 60,  // seat block allocated to the agency
        TransportType.Train => 48,
        TransportType.Bus => 40,
        TransportType.Cruise => 80,
        _ => 40
    };

    public async Task<bool> SeedAsync(CancellationToken cancellationToken = default)
    {
        if (await db.Customers.AnyAsync(cancellationToken))
        {
            logger.LogInformation("Sample data seeding skipped: database already contains data");
            return false;
        }

        logger.LogInformation("Seeding sample data (customers, trips, bookings)...");
        var random = new Random(20241118);
        var now = DateTime.UtcNow;

        // ----- Customers -----
        var customers = People.Select((p, i) => new Customer
        {
            FirstName = p.First,
            LastName = p.Last,
            Email = $"{Slug(p.First)}.{Slug(p.Last)}@example.com",
            Phone = p.Phone,
            City = p.City,
            Country = p.Country,
            CreatedAt = now.AddDays(-random.Next(20, 400)).AddMinutes(-random.Next(0, 1440))
        }).ToList();
        db.Customers.AddRange(customers);

        // ----- Trips: a spread from ~10 months ago to ~4 months ahead -----
        var trips = new List<Trip>();
        var sequence = 1001;
        for (var i = 0; i < 36; i++)
        {
            var route = Routes[i % Routes.Length];
            var dayOffset = -300 + i * 12 + random.Next(-4, 5);
            var departure = now.Date.AddDays(dayOffset).AddHours(random.Next(5, 22)).AddMinutes(random.Next(0, 4) * 15);
            var priceVariance = 1 + (random.NextDouble() * 0.3 - 0.1); // -10% .. +20%
            var price = Math.Round(route.BasePrice * (decimal)priceVariance / 50) * 50;
            var seats = SeatsFor(route.Transport);

            var status = departure < now ? TripStatus.Completed : TripStatus.Scheduled;
            if (i is 7 or 22) status = TripStatus.Cancelled;
            if (status == TripStatus.Scheduled && i % 9 == 0) status = TripStatus.Delayed;

            trips.Add(new Trip
            {
                TripCode = $"TE-{CodePrefix(route.Transport)}-{sequence++}",
                Source = route.Source,
                Destination = route.Destination,
                TransportType = route.Transport,
                Operator = route.Operator,
                DepartureDate = departure,
                ArrivalDate = departure.AddHours(route.Hours),
                TotalSeats = seats,
                AvailableSeats = seats,
                TicketPrice = price,
                Status = status,
                Description = $"{route.Transport} package from {route.Source} to {route.Destination} operated by {route.Operator}.",
                CreatedAt = departure.AddDays(-random.Next(45, 90)) < now ? departure.AddDays(-random.Next(45, 90)) : now.AddDays(-5)
            });
        }
        db.Trips.AddRange(trips);

        // ----- Bookings -----
        var references = new HashSet<string>();
        var bookings = new List<Booking>();
        for (var i = 0; i < 220; i++)
        {
            var trip = trips[random.Next(trips.Count)];
            var customer = customers[random.Next(customers.Count)];
            var passengers = random.Next(100) switch { < 45 => 1, < 75 => 2, < 90 => 3, < 97 => 4, _ => 6 };

            var bookingDate = trip.DepartureDate.AddDays(-random.Next(2, 75)).AddMinutes(-random.Next(0, 1440));
            if (bookingDate > now) bookingDate = now.AddHours(-random.Next(1, 240));
            if (bookingDate > trip.DepartureDate) continue;

            BookingStatus status;
            if (trip.Status == TripStatus.Cancelled)
            {
                status = BookingStatus.Cancelled;
            }
            else if (trip.DepartureDate < now)
            {
                status = random.Next(100) < 86 ? BookingStatus.Confirmed : BookingStatus.Cancelled;
            }
            else
            {
                var roll = random.Next(100);
                status = roll < 58 ? BookingStatus.Confirmed : roll < 88 ? BookingStatus.Pending : BookingStatus.Cancelled;
            }

            if (status != BookingStatus.Cancelled)
            {
                if (trip.AvailableSeats < passengers) continue;
                trip.AvailableSeats -= passengers;
            }

            string reference;
            do { reference = BookingReferenceGenerator.Create(bookingDate, random); } while (!references.Add(reference));

            bookings.Add(new Booking
            {
                BookingReference = reference,
                Customer = customer,
                Trip = trip,
                Passengers = passengers,
                UnitPrice = trip.TicketPrice,
                TotalPrice = trip.TicketPrice * passengers,
                Status = status,
                BookingDate = bookingDate,
                ConfirmedAt = status == BookingStatus.Confirmed ? bookingDate.AddMinutes(random.Next(5, 600)) : null,
                CancelledAt = status == BookingStatus.Cancelled ? MinDate(bookingDate.AddDays(random.Next(1, 10)), now) : null,
                CancellationReason = status == BookingStatus.Cancelled
                    ? (trip.Status == TripStatus.Cancelled ? "Trip cancelled by operator" : CancellationReasons[random.Next(CancellationReasons.Length)])
                    : null,
                Notes = random.Next(100) < 15 ? Notes[random.Next(Notes.Length)] : null
            });
        }
        db.Bookings.AddRange(bookings);

        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Sample data seeded: {CustomerCount} customers, {TripCount} trips, {BookingCount} bookings",
            customers.Count, trips.Count, bookings.Count);
        return true;
    }

    private static readonly string[] CancellationReasons =
    {
        "Customer changed travel plans",
        "Visa not approved in time",
        "Medical emergency",
        "Duplicate booking",
        "Found a cheaper alternative",
        "Work commitments"
    };

    private static readonly string[] Notes =
    {
        "Window seat requested",
        "Vegetarian meals for all passengers",
        "Travelling with an infant",
        "Corporate booking - invoice to company",
        "Wheelchair assistance required",
        "Honeymoon package - add room upgrade"
    };

    private static DateTime MinDate(DateTime a, DateTime b) => a < b ? a : b;

    private static string Slug(string value) =>
        new string(value.ToLowerInvariant().Where(char.IsLetter).ToArray());
}
