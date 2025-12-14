using project_heelmeesters.Server.Models.Enums;

namespace project_heelmeesters.Server.Models.DTO;

public class DeclarationDto
{
    public int Id { get; set; }
    public required int PatientId { get; set; }
    public required int AppointmentId { get; set; }
    public required int SpecialistId { get; set; }
    public required int InsurerId { get; set; }
    public required string Insurer { get; set; }
    public required string Status { get; set; } = DeclarationStatus.NotSubmitted;
    public required DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? SubmittedAt { get; set; } = null;
    public List<DeclarationLineDto> Lines { get; set; } = new();
}