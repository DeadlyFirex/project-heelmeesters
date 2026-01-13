using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using project_heelmeesters.Server.Database.Contexts;

namespace project_heelmeesters.Server.Database.Factories;

public class AppointmentsDbContextFactory : IDesignTimeDbContextFactory<AppointmentsContext>
{
    public enum SQLType
    {
        SQLServer,
        SQLite
    }

    public AppointmentsContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppointmentsContext>();

        // Retrieve EF migration type environmental variable and parse to enum SQLType
        var EFMigrationType = Environment.GetEnvironmentVariable("EF_Migration_Type") ?? "SQLServer";
        if (!Enum.TryParse<SQLType>(EFMigrationType, true, out var SQLProvider))
        {
            throw new Exception($"Invalid EF_Migration_Type: {EFMigrationType}");
        }

        Console.WriteLine($"Using EF migration provider: {SQLProvider}");

        // Use SQL Server for migrations
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__MyConnection");
        if (SQLProvider == SQLType.SQLite)
        {

            optionsBuilder.UseSqlite($"Data Source=Output/project_heelmeesters.db",
                sql => sql.MigrationsAssembly("project_heelmeesters.Server")
                ).EnableSensitiveDataLogging();
        }
        else if (!string.IsNullOrWhiteSpace(connectionString) && SQLProvider == SQLType.SQLServer)
        {
            optionsBuilder.UseSqlServer(connectionString,
                sql => sql.MigrationsAssembly("project_heelmeesters.Server")
                );
        }

        return new AppointmentsContext(optionsBuilder.Options);
    }
}