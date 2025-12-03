using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Models.DTO.Referral;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.Interface;
namespace project_heelmeesters.Server.Database.Seeders
{
    public class ReferralSeeder :IDataSeeder
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IHostEnvironment _env;
        private readonly string _basePath;
        private readonly IDictionary<string, string> _basePaths = new Dictionary<string, string>()
        {
            { "Referral", "referral.json" }
        };

        public ReferralSeeder(IServiceProvider serviceProvider, IHostEnvironment env)
        {
            _serviceProvider = serviceProvider;
            _env = env;
            _basePath = Path.Combine(_env.ContentRootPath, "Database/Data");
        }

        public async Task SeedAsync()
        {
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ReferralsDbContext>();

            await context.Database.MigrateAsync();

            await SeedReferralsAsync(context);
        }

        private async Task SeedReferralsAsync(ReferralsDbContext context)
        {
            var path = Path.Combine(_basePath, _basePaths["Referral"]);
            if (!File.Exists(path)) return;

            var json = await File.ReadAllTextAsync(path);
            var items = JsonSerializer.Deserialize<List<Referral>>(json) ?? new List<Referral>();

            foreach (var item in items)
            {
                var exists = await context.Referral.AnyAsync(r => r.Id == item.Id);
                if (!exists)
                {
                    context.Referral.Add(new Referral
                    {
                        Id = item.Id,
                        ReferralCode =  item.ReferralCode,
                        TreatmentId = item.TreatmentId,
                        Description =  item.Description,
                        CreatedAt =  item.CreatedAt,
                        GeneralPractitionerId =  item.GeneralPractitionerId,
                        PatientId =  item.PatientId
                    });
                }
            }

            await context.SaveChangesAsync();
        }
    }
}
