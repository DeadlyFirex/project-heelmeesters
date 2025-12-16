namespace project_heelmeesters.Server.Models.DTO;

public class DeclarationDto
{
    public int Id { get; set; }
    public required int PatientId { get; set; }
    public required string PatientFirstName { get; set; } = string.Empty;
    public required string PatientLastName { get; set; } = string.Empty;
    public required string PatientEmail { get; set; } = string.Empty;
    public required int SpecialistId { get; set; }
    public required string SpecialistFirstName { get; set; } = string.Empty;
    public required string SpecialistLastName { get; set; } = string.Empty;
    public required int InsurerId { get; set; }
    public required string Insurer { get; set; }
    public required DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public required DateTime? SubmittedAt { get; set; } = null;
    public List<DeclarationLineDto> Lines { get; set; } = new();
}