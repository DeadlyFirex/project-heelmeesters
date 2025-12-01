using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Services;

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

builder.Services.AddScoped<PasswordService>();
builder.Services.AddScoped<JwtService>();
// Haal de connection string op (environment variable krijgt prioriteit)
var connectionString = Environment.GetEnvironmentVariable("PROJECT_HEELMEESTERS_DB_URL") ??
                       builder.Configuration.GetConnectionString("UsersDb");

Console.WriteLine($"Connection string: {connectionString}");

// Functie om te testen of SQL Server bereikbaar is
bool CanConnectToSqlServer(string cs)
{
    try
    {
        using var conn = new SqlConnection(cs);
        conn.Open();
        return true;
    }
    catch
    {
        return false;
    }
}

// Bepaal welke database gebruikt gaat worden
var useSqlServer = !string.IsNullOrWhiteSpace(connectionString) && CanConnectToSqlServer(connectionString);

if (useSqlServer)
{
    Console.WriteLine("SQL Server bereikbaar → gebruik SQL Server");
    builder.Services.AddDbContext<UsersDbContext>(options =>
        options.UseSqlServer(connectionString));
}
else
{
    Console.WriteLine("SQL Server NIET bereikbaar → val terug op SQLite");
    builder.Services.AddDbContext<UsersDbContext>(options =>
        options.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning))
               .UseSqlite("Data Source=ph.db"));
}


// JWT configuratie
var jwtSettings = builder.Configuration.GetSection("Jwt");
var jwtKey = jwtSettings["Key"];
var jwtIssuer = jwtSettings["Issuer"];
var jwtAudience = jwtSettings["Audience"];

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,

        ValidateAudience = true,
        ValidAudience = jwtAudience,

        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };
});


var app = builder.Build();

// Zorg dat de database gemigreerd wordt bij opstarten
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<UsersDbContext>();
    var maxRetries = 10;
    var delay = TimeSpan.FromSeconds(5);
    var attempt = 0;
    bool migrated = false;
    Console.WriteLine("Start database migratie...");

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
            if (attempt >= maxRetries)
                throw; // Als alle pogingen mislukt zijn, stop
            System.Threading.Thread.Sleep(delay);
        }
        catch (Exception ex)
        {
            // Voor SQLite en andere EF Core exceptions
            attempt++;
            Console.WriteLine($"Migratie poging {attempt}/{maxRetries} mislukt: {ex.Message}");
            if (attempt >= maxRetries)
                throw;
            System.Threading.Thread.Sleep(delay);
        }
    }
}

// Configure the HTTP request pipeline.
app.UseDefaultFiles();
app.UseStaticFiles();

if (app.Environment.IsDevelopment())
{
    app.UseHttpLogging();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization(); 
app.MapControllers();
app.MapFallbackToFile("/index.html");

app.Run();
