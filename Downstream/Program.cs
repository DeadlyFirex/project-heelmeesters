namespace project_heelmeesters.Downstream;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();

        var app = builder.Build();

        app.UseHttpsRedirection();
        app.UseRouting();
        app.UseAuthorization();

        // Map controller routes
        app.MapControllers();

        // Simple health endpoint
        app.MapGet("/health", () => Results.Ok(new { status = "OK" }));

        // Simple dummy API endpoint
        app.MapGet("/api/hello", () => Results.Ok(new { message = "Hello from dummy backend" }));

        app.Run();
    }
}