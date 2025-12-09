using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Seeders;
using project_heelmeesters.Server.Models.Interface;
using project_heelmeesters.Server.Services;
using project_heelmeesters.Server.Utilities;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.WithOrigins("http://localhost:55050")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddLogging(loggingBuilder =>
    loggingBuilder.AddDebug()
        .AddConsole()
        .SetMinimumLevel(LogLevel.Information)
);
builder.Services.AddHttpLogging(o => { });
builder.Services.AddScoped<PasswordService>();
builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<IAuditService, AuditService>();
builder.Services.AddScoped<IDataSeeder, UserSeeder>();
builder.Services.AddScoped<IDataSeeder, DeclarationsSeeder>();
builder.Services.AddScoped<IDataSeeder, TreatmentSeeder>();
builder.Services.AddScoped<IDataSeeder, ReferralSeeder>(); 
builder.Services.AddScoped<IDataSeeder, AppointmentSeeder>();
builder.Services.AddScoped<IDataSeeder, InsurerSeeder>();

// Retrieve the connection string from environment variable
var connectionString = Environment.GetEnvironmentVariable("PROJECT_HEELMEESTERS_DB_URL");
// TODO: We can't use Console.WriteLine in ASP.NET Core logging, but for simplicity in this example we will.
Console.WriteLine($"Connection string: {connectionString}");

// Decide whether to use a remote SQL Server or local SQLite
var useSqlServer = !string.IsNullOrWhiteSpace(connectionString) &&
                   DatabaseUtilities.TestDatabaseConnection(connectionString);
// Register DbContexts
Console.WriteLine(useSqlServer ? "Using SQL Server database" : "Using SQLite database");
DatabaseUtilities.RegisterDbContext<UsersDbContext>(builder, connectionString);
DatabaseUtilities.RegisterDbContext<TreatmentsDbContext>(builder, connectionString);
DatabaseUtilities.RegisterDbContext<ReferralsDbContext>(builder, connectionString);
DatabaseUtilities.RegisterDbContext<AppointmentsDbContext>(builder, connectionString);
DatabaseUtilities.RegisterDbContext<InsurersDbContext>(builder, connectionString);
DatabaseUtilities.RegisterDbContext<DeclarationsDbContext>(builder, connectionString);

// JWT configuration
var jwtSettings = builder.Configuration.GetSection("Jwt");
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
            ValidIssuer = jwtSettings["Issuer"],

            ValidateAudience = true,
            ValidAudience = jwtSettings["Audience"],

            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"] ?? string.Empty))
        };
    });

var app = builder.Build();

// Ensure database is migrated on startup with retry logic
using (var scope = app.Services.CreateScope())
{
    var usersDb = scope.ServiceProvider.GetRequiredService<UsersDbContext>();
    var appointmentsDb = scope.ServiceProvider.GetRequiredService<AppointmentsDbContext>();
    var declarationsDb = scope.ServiceProvider.GetRequiredService<DeclarationsDbContext>();
    
    const int maxRetries = 3;
    var delay = TimeSpan.FromSeconds(5);

    for (var attempts = 0; attempts < maxRetries; attempts++)
        try
        {
            usersDb.Database.Migrate();
            appointmentsDb.Database.Migrate();
            declarationsDb.Database.Migrate();
            Console.WriteLine("Database migrations successfully completed.");
            break;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Migration attempt {attempts}/{maxRetries} failed: {ex.Message}");
            Thread.Sleep(delay);
        }
}

// Run seeders at startup
using (var scope = app.Services.CreateScope())
{
    var userSeeder = scope.ServiceProvider.GetRequiredService<IDataSeeder>();
    await userSeeder.SeedAsync();

    var declarationSeeder = scope.ServiceProvider.GetRequiredService<IDataSeeder>();
    await declarationSeeder.SeedAsync();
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

app.UseCors("AllowFrontend");
app.UseAuthorization();
app.MapControllers();
app.MapFallbackToFile("/index.html");

app.Run();