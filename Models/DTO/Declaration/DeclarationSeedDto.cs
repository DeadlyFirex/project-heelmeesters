namespace project_heelmeesters.Server.Models.DTO.Declaration;

public class DeclarationSeedDto
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public int AppointmentId { get; set; }
    public int SpecialistId { get; set; }

    public required int InsurerId { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? SubmittedAt { get; set; }
}