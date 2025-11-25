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
                       builder.Configuration.GetConnectionString("PROJECT_HEELMEESTERS_DB_URL");

if (string.IsNullOrEmpty(connectionString))
{
    builder.Services.AddDbContext<MyCarsDbContext>(options => 
        options.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning))
                .UseSqlite("Data Source=ph.db")
        );
}
else
{
    builder.Services.AddDbContext<MyCarsDbContext>(options => options.UseSqlServer(connectionString));
}

var app = builder.Build();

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
    app.UseHttpLogging();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.MapFallbackToFile("/index.html");
app.Run();
