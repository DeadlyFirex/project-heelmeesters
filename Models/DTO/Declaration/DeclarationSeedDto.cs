namespace project_heelmeesters.Server.Models.DTO.Declaration;

public class DeclarationSeedDto
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public int AppointmentId { get; set; }
    public int SpecialistId { get; set; }

    public required string InsurerIdentifier { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? SubmittedAt { get; set; }

    public List<DeclarationLineSeedDto> Lines { get; set; } = new();
}

public class DeclarationLineSeedDto
{
    public int Id { get; set; }

    public required string TreatmentCode { get; set; }
    public required string Description { get; set; }

    public decimal TreatmentAmount { get; set; }
}