using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.DTO.Declaration;

namespace project_heelmeesters.Server.Database.Seeders;

public class DeclarationSeeder
{
    private const string DeclarationsFileName = "declaration.json";
    private const string DeclarationLinesFileName = "declarationLine.json";

    private readonly DeclarationsDbContext _context;
    private readonly IHostEnvironment _env;
    private readonly string _basePath;

    public DeclarationSeeder(DeclarationsDbContext context, IHostEnvironment env)
    {
        _context = context;
        _env = env;
        _basePath = Path.Combine(_env.ContentRootPath, "Database", "Data");
    }

    public async Task SeedAsync()
    {
        await SeedDeclarationsAsync();
        await SeedDeclarationLinesAsync();
    }

    private async Task SeedDeclarationsAsync()
    {
        // If there are already declarations, skip seeding
        if (await _context.Declaration.AnyAsync())
        {
            return;
        }

        var path = Path.Combine(_basePath, DeclarationsFileName);
        if (!File.Exists(path))
        {
            return;
        }

        var json = await File.ReadAllTextAsync(path);

        var items = JsonSerializer.Deserialize<List<DeclarationSeedDto>>(
                       json,
                       new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                   ) ?? new List<DeclarationSeedDto>();

        foreach (var dto in items)
        {
            var exists = await _context.Declaration.AnyAsync(d => d.Id == dto.Id);
            if (exists)
            {
                continue;
            }

            var declaration = new Declaration
            {
                Id = dto.Id,
                PatientId = dto.PatientId,
                AppointmentId = dto.AppointmentId,
                SpecialistId = dto.SpecialistId,
                InsurerId = dto.InsurerId,
                CreatedAt = dto.CreatedAt,
                SubmittedAt = dto.SubmittedAt
            };

            _context.Declaration.Add(declaration);
        }

        await _context.SaveChangesAsync();
    }

    private async Task SeedDeclarationLinesAsync()
    {
        // If there are already declaration lines, skip seeding
        if (await _context.DeclarationLine.AnyAsync())
        {
            return;
        }

        var path = Path.Combine(_basePath, DeclarationLinesFileName);
        if (!File.Exists(path))
        {
            return;
        }

        var json = await File.ReadAllTextAsync(path);

        var items = JsonSerializer.Deserialize<List<DeclarationLineSeedDto>>(
                       json,
                       new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                   ) ?? new List<DeclarationLineSeedDto>();

        foreach (var dto in items)
        {
            var exists = await _context.DeclarationLine.AnyAsync(l => l.Id == dto.Id);
            if (exists)
            {
                continue;
            }

            var line = new DeclarationLine
            {
                Id = dto.Id,
                DeclarationId = dto.DeclarationId,
                TreatmentCode = dto.TreatmentCode,
                Description = dto.Description,
                TreatmentAmount = dto.TreatmentAmount
            };

            _context.DeclarationLine.Add(line);
        }

        await _context.SaveChangesAsync();
    }
}