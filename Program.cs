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
builder.Services.AddScoped<IDataSeeder, EmployeeSeeder>();
builder.Services.AddScoped<IDataSeeder, PatientSeeder>();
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
DatabaseUtilities.RegisterDbContext<EmployeesDbContext>(builder, connectionString);
DatabaseUtilities.RegisterDbContext<PatientsDbContext>(builder, connectionString);
DatabaseUtilities.RegisterDbContext<TreatmentsDbContext>(builder, connectionString);
DatabaseUtilities.RegisterDbContext<ReferralsDbContext>(builder, connectionString);
DatabaseUtilities.RegisterDbContext<AppointmentsDbContext>(builder, connectionString);
DatabaseUtilities.RegisterDbContext<InsurersDbContext>(builder, connectionString);
DatabaseUtilities.RegisterDbContext<DeclarationsDbContext>(builder, connectionString);
DatabaseUtilities.RegisterDbContext<AuditsDbContext>(builder, connectionString);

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
    var appointmentsDb = scope.ServiceProvider.GetRequiredService<AppointmentsDbContext>();
    var declarationsDb = scope.ServiceProvider.GetRequiredService<DeclarationsDbContext>();
    var employeesDb = scope.ServiceProvider.GetRequiredService<EmployeesDbContext>();
    var patientsDb = scope.ServiceProvider.GetRequiredService<PatientsDbContext>();
    var treatmentsDb = scope.ServiceProvider.GetRequiredService<TreatmentsDbContext>();
    var referralsDb = scope.ServiceProvider.GetRequiredService<ReferralsDbContext>();
    var insurersDb = scope.ServiceProvider.GetRequiredService<InsurersDbContext>();
    var auditsDb = scope.ServiceProvider.GetRequiredService<AuditsDbContext>();
    
    const int maxRetries = 3;
    var delay = TimeSpan.FromSeconds(5);

    for (var attempts = 0; attempts < maxRetries; attempts++)
        try
        {
            appointmentsDb.Database.Migrate();
            declarationsDb.Database.Migrate();
            employeesDb.Database.Migrate();
            patientsDb.Database.Migrate();
            treatmentsDb.Database.Migrate();
            referralsDb.Database.Migrate();
            insurersDb.Database.Migrate();
            auditsDb.Database.Migrate();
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

app.UseCors("AllowFrontend");
app.UseAuthorization();
app.MapControllers();
app.MapFallbackToFile("/index.html");


app.Run();
