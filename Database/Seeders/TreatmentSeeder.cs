using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Models.DTO.Treatment;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.Interface;


namespace project_heelmeesters.Server.Database.Seeders
{
    public class TreatmentSeeder : IDataSeeder
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IHostEnvironment _env;
        private readonly string _basePath;
        private readonly IDictionary<string, string> _basePaths = new Dictionary<string, string>()
        {
            { "Treatment", "treatment.json" }
        };

        public TreatmentSeeder(IServiceProvider serviceProvider, IHostEnvironment env)
        {
            _serviceProvider = serviceProvider;
            _env = env;
            _basePath = Path.Combine(_env.ContentRootPath, "Database/Data");
        }

        public async Task SeedAsync()
        {
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<TreatmentsDbContext>();

            await context.Database.MigrateAsync();

            await SeedTreatmentsAsync(context);
        }

        private async Task SeedTreatmentsAsync(TreatmentsDbContext context)
        {
            var path = Path.Combine(_basePath, _basePaths["Treatment"]);
            if (!File.Exists(path)) return;

            var json = await File.ReadAllTextAsync(path);
            var items = JsonSerializer.Deserialize<List<Treatment>>(json) ?? new List<Treatment>();

            foreach (var item in items)
            {
                var exists = await context.Treatment.AnyAsync(r => r.Id == item.Id);
                if (!exists)
                {
                    context.Treatment.Add(new Treatment
                    {
                        Id = item.Id,
                        TreatmentCode = item.TreatmentCode,
                        SpecialismId = item.SpecialismId,
                        Description = item.Description,
                        Duration = item.Duration,
                        Price = item.Price
                    });
                }
            }

            await context.SaveChangesAsync();
        }
    }
}
