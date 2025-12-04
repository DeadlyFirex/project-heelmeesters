using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Data;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Seeders;

public static class DeclarationSeeder
{
    public static async Task SeedAsync(DeclarationsDbContext context, CancellationToken cancellationToken = default)
    {
        if (await context.Declaration.AnyAsync(cancellationToken))
        {
            return;
        }

        var seedDeclarations = DeclarationSeedData.GetDeclarations();

        foreach (var dto in seedDeclarations)
        {
            var declaration = new Declaration
            {
                PatientId = dto.PatientId,
                AppointmentId = dto.AppointmentId,
                SpecialistId = dto.SpecialistId,
                InsurerIdentifier = dto.InsurerIdentifier,
                Status = dto.Status,
                CreatedAt = dto.CreatedAt,
                SubmittedAt = dto.SubmittedAt
            };

            foreach (var lineDto in dto.Lines)
            {
                declaration.Lines.Add(new DeclarationLine
                {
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