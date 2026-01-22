using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Seeders;
using project_heelmeesters.Server.Models.Enums;
using project_heelmeesters.Server.Models.Interface;
using project_heelmeesters.Server.Services;
using project_heelmeesters.Server.Utilities;

var builder = WebApplication.CreateBuilder(args);

// Voeg toe bij services
builder.Services.AddHttpLogging(logging =>
{
    logging.LoggingFields = Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.All;
});

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddAuthorization();
builder.Services.AddHttpLogging();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.WithOrigins("http://localhost:8080")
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

// Register the HttpLogging service
builder.Services.AddHttpLogging();

// Decide if database should be seeded
var useSeeders = bool.TryParse(Environment.GetEnvironmentVariable("UseDatabaseSeeders"), out var parsed) && parsed;
Console.WriteLine($"Using seeders: {useSeeders}");
builder.Services.AddHttpLogging(o => { });
if (builder.Environment.IsDevelopment() || (builder.Environment.IsProduction() && useSeeders) )
{
    builder.Services.AddScoped<IDataSeeder, InsurerSeeder>();
    
    builder.Services.AddScoped<IDataSeeder, UserSeeder>();
    builder.Services.AddScoped<IDataSeeder, EmployeeSeeder>();
    builder.Services.AddScoped<IDataSeeder, PatientSeeder>();

    builder.Services.AddScoped<IDataSeeder, MedicalRecordSeeder>();
    builder.Services.AddScoped<IDataSeeder, TreatmentSeeder>();
    builder.Services.AddScoped<IDataSeeder, ReferralSeeder>(); 
    builder.Services.AddScoped<IDataSeeder, AppointmentSeeder>();
    builder.Services.AddScoped<IDataSeeder, DeclarationSeeder>();
    builder.Services.AddScoped<IUserImportService, UserImportService>();
    builder.Services.AddScoped<IEmployeeImportService, EmployeeImportService>();
}

var downstreamServiceUrl = builder.Configuration.GetSection("DownstreamService")["BaseUrl"];
builder.Services.AddHttpClient<IDeclarationService, DeclarationService>(client =>
{
    client.BaseAddress = new Uri(downstreamServiceUrl ?? throw new InvalidOperationException("Insurer service URL not configured."));
});

// Retrieve the connection string from environment variable
var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__MyConnection");
Console.WriteLine($"Connection string: {connectionString}");

// Chose SQL server type
var databaseProvider =
    !builder.Environment.IsDevelopment()
        ? SQLTypeEnum.SQLServer
        : SQLTypeEnum.SQLite;

switch (databaseProvider)
{
    case SQLTypeEnum.SQLite:
        Console.WriteLine("Using SQLite database");
        break;
    case SQLTypeEnum.SQLServer:
        Console.WriteLine($"Using SQL Server database");
        break;
}

// Register the DB context
DatabaseUtilities.RegisterDbContext<SchemaDbContext>(builder, databaseProvider, connectionString);

// Register services
builder.Services.AddScoped<PasswordService>();
builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<IAuditService, AuditService>();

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

// Run seeders at startup
using (var scope = app.Services.CreateScope())
{
    var seeders = scope.ServiceProvider
        .GetServices<IDataSeeder>()
        .OrderBy(s => s.Order)
        .ToList();

    foreach (var seeder in seeders)
    {
        await seeder.SeedAsync();
        Console.WriteLine("Yo im seeding bruh!");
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

// Simple health endpoint
app.MapGet("/health", () => Results.Ok(new { status = "OK" }));

app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapFallbackToFile("/index.html");


app.Run();
