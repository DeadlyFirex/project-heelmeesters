namespace project_heelmeesters.Server.Models.DTO;

public class MedicalRecordDto
{
    public required int Id { get; set; }
    public required int PatientId { get; set; }
    public string? Diagnoses { get; set; } = string.Empty;
    public string? MedicalReports { get; set; } = string.Empty;
}

