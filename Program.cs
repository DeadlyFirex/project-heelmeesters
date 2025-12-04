using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.IdentityModel.Tokens;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Seeders;
using project_heelmeesters.Server.Models.Interface;
using project_heelmeesters.Server.Services;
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

builder.Services.AddHttpLogging(_ => { });

builder.Services.AddScoped<PasswordService>();
builder.Services.AddScoped<JwtService>();

// Existing user seeder
builder.Services.AddScoped<IDataSeeder, UserSeeder>();

// Retrieve the connection string from environment variable
var connectionString = Environment.GetEnvironmentVariable("PROJECT_HEELMEESTERS_DB_URL");
Console.WriteLine($"Connection string: {connectionString}");

// Decide whether to use a remote SQL Server or local SQLite
var useSqlServer = !string.IsNullOrWhiteSpace(connectionString) &&
                   DatabaseUtilities.TestDatabaseConnection(connectionString);

if (useSqlServer)
{
    Console.WriteLine("Using SQL Server database");

    builder.Services.AddDbContext<UsersDbContext>(options =>
        options.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning))
            .UseSqlServer(connectionString));

    // EXTRA: register DeclarationsDbContext (same provider/connection)
    builder.Services.AddDbContext<DeclarationsDbContext>(options =>
        options.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning))
            .UseSqlServer(connectionString));
}
else
{
    Console.WriteLine("Using SQLite database");

    builder.Services.AddDbContext<UsersDbContext>(options =>
        options.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning))
            .UseSqlite("Data Source=ph.db")
            .EnableSensitiveDataLogging());

    // EXTRA: register DeclarationsDbContext (same SQLite file)
    builder.Services.AddDbContext<DeclarationsDbContext>(options =>
        options.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning))
            .UseSqlite("Data Source=ph.db")
            .EnableSensitiveDataLogging());
}

// JWT configuration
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
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey ?? string.Empty))
        };
    });

var app = builder.Build();

// Ensure databases are migrated on startup
using (var scope = app.Services.CreateScope())
{
    var usersDb = scope.ServiceProvider.GetRequiredService<UsersDbContext>();
    var declarationsDb = scope.ServiceProvider.GetRequiredService<DeclarationsDbContext>();

    var maxRetries = 3;
    var delay = TimeSpan.FromSeconds(5);
    var attempt = 0;

    for (var attempts = 0; attempts < maxRetries; attempts++)
    {
        try
        {
            usersDb.Database.Migrate();
            declarationsDb.Database.Migrate();
            Console.WriteLine("Database migrations successfully completed.");
            break;
        }
        catch (Exception ex)
        {
            attempt++;
            Console.WriteLine($"Migration attempt {attempt}/{maxRetries} failed: {ex.Message}");
            if (attempt >= maxRetries)
            {
                throw;
            }

            Thread.Sleep(delay);
        }
    }
}

// Run seeders at startup
using (var scope = app.Services.CreateScope())
{
    // Existing user seeder
    var userSeeder = scope.ServiceProvider.GetRequiredService<IDataSeeder>();
    await userSeeder.SeedAsync();

    // EXTRA: run declaration seeder
    var declarationsDb = scope.ServiceProvider.GetRequiredService<DeclarationsDbContext>();
    await DeclarationSeeder.SeedAsync(declarationsDb);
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