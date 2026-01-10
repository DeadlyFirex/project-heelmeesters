using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using project_heelmeesters.Server.Database.Contexts;

namespace project_heelmeesters.Server.Database.Factories;

public class InsurersDbContextFactory : IDesignTimeDbContextFactory<InsurersContext>
{
    public InsurersContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<InsurersContext>();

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
            
            optionsBuilder.UseSqlite($"Data Source={nameof(InsurersContext)}.db", 
                sql => sql.MigrationsAssembly("project_heelmeesters.Server")
            ).EnableSensitiveDataLogging();
        }
        else
        {
            optionsBuilder.UseSqlServer(connectionString, 
                sql => sql.MigrationsAssembly("project_heelmeesters.Server")
            );
        }

        return new InsurersContext(optionsBuilder.Options);
    }
}