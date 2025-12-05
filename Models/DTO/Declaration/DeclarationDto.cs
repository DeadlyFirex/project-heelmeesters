namespace project_heelmeesters.Server.Models.DTO.Declaration;

public class DeclarationDto
{
    public int Id { get; set; }
    public required int PatientId { get; set; }
    public required int AppointmentId { get; set; }
    public required int SpecialistId { get; set; }

    public required int InsurerId { get; set; }

    public required DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? SubmittedAt { get; set; } = null;
}