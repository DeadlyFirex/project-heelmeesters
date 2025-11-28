using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using project_heelmeesters.Server.Database.Contexts;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddLogging(builder => 
    builder.AddDebug() 
        .AddConsole() 
        .SetMinimumLevel(LogLevel.Information)
);
builder.Services.AddHttpLogging(o => { });

// Prefer environment variable for connection string if present
var connectionString = Environment.GetEnvironmentVariable("PROJECT_HEELMEESTERS_DB_URL") ?? 
                       builder.Configuration.GetConnectionString("UsersDb");
Console.WriteLine(connectionString);

if (string.IsNullOrEmpty(connectionString))
{
    builder.Services.AddDbContext<UsersDbContext>(options =>
        options.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning))
               .UseSqlite("Data Source=ph.db")
    );
}
else
{
    builder.Services.AddDbContext<UsersDbContext>(options => options.UseSqlServer(connectionString));
}

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<UsersDbContext>();
    var maxRetries = 10;
    var delay = TimeSpan.FromSeconds(5);
    var attempt = 0;
    bool migrated = false;
    Console.WriteLine("Het werkt");
    while (!migrated && attempt < maxRetries)
    {
        try
        {
            db.Database.Migrate();
            migrated = true;
            Console.WriteLine("Database migratie succesvol.");
        }
        catch (SqlException ex)
        {
            attempt++;
            Console.WriteLine($"Database niet bereikbaar (poging {attempt}/{maxRetries}): {ex.Message}");
            if (attempt >= maxRetries) throw; // Als we alle pogingen hebben gehad, fout gooien
            System.Threading.Thread.Sleep(delay);
        }
    }
}

app.UseDefaultFiles();
app.UseStaticFiles();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseHttpLogging();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.MapFallbackToFile("/index.html");
app.Run();
