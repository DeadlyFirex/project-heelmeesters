namespace project_heelmeesters.Server.Models.DTO;

public class ReferralDto
{
    public int Id { get; set; }
    public required string Description { get; set; }
    public required DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public required int TreatmentId { get; set; }
    public required int SpecialismId { get; set; }
    public required int GeneralPractitionerId { get; set; }
    public required int PatientId { get; set; }
}
