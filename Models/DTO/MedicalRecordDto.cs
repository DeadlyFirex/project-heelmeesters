namespace project_heelmeesters.Server.Models.DTO;

public class MedicalRecordDto
{
    public required int Id { get; set; }
    public required int PatientId { get; set; }
    public required int SpecialistId { get; set; }
    public required DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? Diagnoses { get; set; } = string.Empty;
    public string? MedicalReports { get; set; } = string.Empty;
    public string? Description { get; set; } = string.Empty;
}

