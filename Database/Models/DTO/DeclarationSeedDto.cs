using project_heelmeesters.Server.Modules;

namespace project_heelmeesters.Server.Models.DTO;

public record DeclarationLineSeedDto(
    string TreatmentCode,
    string Description,
    decimal TreatmentAmount);

public record DeclarationSeedDto(
    int PatientId,
    int AppointmentId,
    int SpecialistId,
    string InsurerIdentifier,
    DeclarationStatus Status,
    DateTime CreatedAt,
    DateTime? SubmittedAt,
    IReadOnlyList<DeclarationLineSeedDto> Lines);