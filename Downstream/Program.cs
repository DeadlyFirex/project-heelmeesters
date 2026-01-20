using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Downstream.Database.Contexts;
using project_heelmeesters.Downstream.Models.Enums;
using project_heelmeesters.Downstream.Utilities;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Retrieve the connection string from environment variable
var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__MyConnection");
Console.WriteLine($"Connection string: {connectionString}");

// Chose SQL server type
var databaseProvider =
    !builder.Environment.IsDevelopment()
        ? SqlTypeEnum.SqlServer
        : SqlTypeEnum.SqLite;

switch (databaseProvider)
{
    case SqlTypeEnum.SqLite:
        Console.WriteLine("Using SQLite database");
        break;
    case SqlTypeEnum.SqlServer:
        Console.WriteLine($"Using SQL Server database");
        break;
}

// Register the DB context
DatabaseUtilities.RegisterDbContext<SchemaDbContext>(builder, databaseProvider, connectionString);

var app = builder.Build();

// Ensure database is migrated on startup with retry logic
using (var scope = app.Services.CreateScope())
{
    var dbContexts = new DbContext[]
    {
        scope.ServiceProvider.GetRequiredService<SchemaDbContext>(),
    };

    const int maxRetries = 3;
    var delay = TimeSpan.FromSeconds(5);

    for (var attempts = 0; attempts < maxRetries; attempts++)
    {
        try
        {
            foreach (var dbContext in dbContexts)
            {
                dbContext.Database.Migrate();
            }
            Console.WriteLine("Database migrations successfully completed.");
            break;
        }
        catch (Exception ex)
        {
            if (attempts == maxRetries - 1)
            {
                Console.WriteLine("Max migration attempts reached.");
            }
            Console.WriteLine($"Migration attempt {attempts + 1}/{maxRetries} failed: {ex.Message}");
            Thread.Sleep(delay);
        }
    }
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

// Map controller routes
app.MapControllers();

// Simple health endpoint
app.MapGet("/health", () => Results.Ok(new { status = "OK" }));

app.Run();
