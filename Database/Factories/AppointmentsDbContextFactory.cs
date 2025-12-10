using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using project_heelmeesters.Server.Database.Contexts;

namespace project_heelmeesters.Server.Database.Factories;

public class AppointmentsDbContextFactory : IDesignTimeDbContextFactory<AppointmentsDbContext>
{
    public AppointmentsDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppointmentsDbContext>();

        // Use SQL Server for migrations
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = Environment.GetEnvironmentVariable("PROJECT_HEELMEESTERS_DB_URL");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            optionsBuilder.UseSqlite($"Data Source={nameof(UsersDbContext)}.db");
        }
        else
        {
            optionsBuilder.UseSqlServer(connectionString);
        }

        return new AppointmentsDbContext(optionsBuilder.Options);
    }
}