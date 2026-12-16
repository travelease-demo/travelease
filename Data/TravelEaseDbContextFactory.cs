using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using TravelEase.Configuration;

namespace TravelEase.Data;

/// <summary>
/// Used only by the "dotnet ef" CLI at design time (migrations add / database update / migrations script).
/// It reads the same configuration sources as the app, so DB_HOST / DB_PASSWORD etc. work here too.
/// </summary>
public sealed class TravelEaseDbContextFactory : IDesignTimeDbContextFactory<TravelEaseDbContext>
{
    public TravelEaseDbContext CreateDbContext(string[] args)
    {
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";

        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile($"appsettings.{environment}.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var options = new DbContextOptionsBuilder<TravelEaseDbContext>()
            .UseNpgsql(DatabaseConnectionResolver.Resolve(configuration))
            .Options;

        return new TravelEaseDbContext(options);
    }
}
