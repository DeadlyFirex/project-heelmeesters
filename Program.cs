using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.IdentityModel.Tokens;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Seeders;
using project_heelmeesters.Server.Utilities;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddLogging(loggingBuilder =>
    loggingBuilder.AddDebug()
        .AddConsole()
        .SetMinimumLevel(LogLevel.Information)
);
builder.Services.AddHttpLogging(o => { });

// Retrieve the connection string from environment variable
var connectionString = Environment.GetEnvironmentVariable("PROJECT_HEELMEESTERS_DB_URL");
// TODO: We can't use Console.WriteLine in ASP.NET Core logging, but for simplicity in this example we will.
Console.WriteLine($"Connection string: {connectionString}");

// Decide whether to use a remote SQL Server or local SQLite
var useSqlServer = !string.IsNullOrWhiteSpace(connectionString) &&
                   DatabaseUtilities.TestDatabaseConnection(connectionString);
if (useSqlServer)
{
    Console.WriteLine("Using SQL Server database");
    builder.Services.AddDbContext<UsersDbContext>(options =>
        options.UseSqlServer(connectionString));
}
else
{
    Console.WriteLine("Using SQLite database");
    builder.Services.AddDbContext<UsersDbContext>(options =>
        options.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning))
            .UseSqlite("Data Source=ph.db").EnableSensitiveDataLogging());
}

// Register the data seeder
builder.Services.AddScoped<IDataSeeder, UserSeeder>();

// Add authentication
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]);

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(key),

            ClockSkew = TimeSpan.Zero
        }; 
    });

var app = builder.Build();

// Ensure database is migrated on startup with retry logic
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<UsersDbContext>();
    var maxRetries = 10;
    var delay = TimeSpan.FromSeconds(5);
    var attempt = 0;

    for (var attempts = 0; attempts < maxRetries; attempts++)
        try
        {
            db.Database.Migrate();
            Console.WriteLine("Database migrations successfully completed.");
            break;
        }
        catch (Exception ex)
        {
            attempt++;
            Console.WriteLine($"Migration attempt {attempt}/{maxRetries} failed: {ex.Message}");
            if (attempt >= maxRetries)
                throw;
            Thread.Sleep(delay);
        }
}

// Run seeders at startup
using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<IDataSeeder>();
    await seeder.SeedAsync();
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

app.UseAuthorization();
app.MapControllers();
app.MapFallbackToFile("/index.html");

app.Run();