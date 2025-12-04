using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.DTO.Declaration;

namespace project_heelmeesters.Server.Database.Seeders;

public static class DeclarationSeeder
{
    private const string DataFileName = "declaration.json";

    public static async Task SeedAsync(
        DeclarationsDbContext context,
        IHostEnvironment env,
        CancellationToken cancellationToken = default)
    {
        // Avoid reseeding when declarations already exist
        if (await context.Declaration.AnyAsync(cancellationToken))
        {
            return;
        }

        var basePath = Path.Combine(env.ContentRootPath, "Database", "Data");
        var path = Path.Combine(basePath, DataFileName);

        if (!File.Exists(path))
        {
            return;
        }

        var json = await File.ReadAllTextAsync(path, cancellationToken);

        var items = JsonSerializer.Deserialize<List<DeclarationSeedDto>>(json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<DeclarationSeedDto>();

        foreach (var dto in items)
        {
            // Simple “already exists?” check
            var exists = await context.Declaration
                .AnyAsync(d => d.Id == dto.Id, cancellationToken);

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
                InsurerIdentifier = dto.InsurerIdentifier,
                CreatedAt = dto.CreatedAt,
                SubmittedAt = dto.SubmittedAt
            };

            foreach (var lineDto in dto.Lines)
            {
                declaration.Lines.Add(new DeclarationLine
                {
                    Id = lineDto.Id,

                    // Link this line to its parent declaration
                    DeclarationId = declaration.Id,
                    Declaration = declaration,

                    TreatmentCode = lineDto.TreatmentCode,
                    Description = lineDto.Description,
                    TreatmentAmount = lineDto.TreatmentAmount
                });
            }

            context.Declaration.Add(declaration);
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}