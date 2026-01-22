using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using project_heelmeesters.Downstream.Database.Contexts;
using project_heelmeesters.Downstream.Models.Enums;

namespace project_heelmeesters.Downstream.Database.Factories;

public class SchemaDbContextFactory : IDesignTimeDbContextFactory<SchemaDbContext>
{
    public SchemaDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<SchemaDbContext>();

        // Retrieve EF migration type environmental variable and parse to enum SQLType
        var efMigrationType = Environment.GetEnvironmentVariable("EF_Migration_Type") ?? "Sqlite";
        if (!Enum.TryParse<SQLTypeEnum>(efMigrationType, true, out var sqlProvider))
        {
            throw new Exception($"Invalid EF_Migration_Type: {efMigrationType}");
        }

        Console.WriteLine($"Using EF migration provider: {sqlProvider}");

        // Use SQLite for migrations
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__MyConnection");
        if (sqlProvider == SQLTypeEnum.SQLite)
        {
            optionsBuilder.UseSqlite($"Data Source=Output/project_heelmeesters.db",
                sql => sql.MigrationsAssembly("project_heelmeesters.Downstream")
                ).EnableSensitiveDataLogging();
        }
        else if (!string.IsNullOrWhiteSpace(connectionString) && sqlProvider == SQLTypeEnum.SQLServer)
        {
            optionsBuilder.UseSqlServer(connectionString,
                sql => sql.MigrationsAssembly("project_heelmeesters.Downstream")
                );
        }

        return new SchemaDbContext(optionsBuilder.Options);
    }
}