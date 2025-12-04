using project_heelmeesters.Server.Models.DTO;
using project_heelmeesters.Server.Modules;

namespace project_heelmeesters.Server.Database.Data;

public static class DeclarationSeedData
{
    public static IReadOnlyList<DeclarationSeedDto> GetDeclarations()
    {
        return new List<DeclarationSeedDto>
        {
            new DeclarationSeedDto(
                PatientId: 1,
                AppointmentId: 1,
                SpecialistId: 1,
                InsurerIdentifier: "INS-ABC",
                Status: DeclarationStatus.ReadyToSubmit,
                CreatedAt: DateTime.UtcNow.AddDays(-2),
                SubmittedAt: null,
                Lines: new List<DeclarationLineSeedDto>
                {
                    new(
                        TreatmentCode: "TREAT-001",
                        Description: "Initial intake and assessment",
                        TreatmentAmount: 125.00m
                    ),
                    new(
                        TreatmentCode: "TREAT-002",
                        Description: "Follow-up consultation",
                        TreatmentAmount: 75.00m
                    )
                }
            ),
            new DeclarationSeedDto(
                PatientId: 2,
                AppointmentId: 2,
                SpecialistId: 2,
                InsurerIdentifier: "INS-XYZ",
                Status: DeclarationStatus.Submitted,
                CreatedAt: DateTime.UtcNow.AddDays(-5),
                SubmittedAt: DateTime.UtcNow.AddDays(-4),
                Lines: new List<DeclarationLineSeedDto>
                {
                    new(
                        TreatmentCode: "TREAT-010",
                        Description: "Physiotherapy session",
                        TreatmentAmount: 60.00m
                    )
                }
            )
        };
    }
}