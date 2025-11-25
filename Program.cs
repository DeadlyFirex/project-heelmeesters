using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Code hiervoor en hierna laten staan.
// De code hieronder is toevoeging. Zorg dat je deze ook hebt.

builder.Services.AddLogging(builder =>
builder.AddDebug()
.AddConsole()
.SetMinimumLevel(LogLevel.Information));

// Prefer environment variable for connection string if present
var connectionString = Environment.GetEnvironmentVariable("PROJECT_HEELMEESTERS_{{JouwConnectieNaam}}")
?? builder.Configuration.GetConnectionString("{{JouwConnectieNaam}}");
Console.WriteLine($"Using connection string: {connectionString}");

// builder.Services.AddDbContext<MyCarsDbContext>(options => 
//     options.UseSqlServer(connectionString)
// );

using (var scope = app.Services.CreateScope())
{
    // Bij het opstarten zal hij de database migraties uitvoeren.
    var db = scope.ServiceProvider.GetRequiredService<MyCarsDbContext>();
    db.Database.Migrate();
}

app.UseDefaultFiles();
app.UseStaticFiles();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("/index.html");

app.Run();
