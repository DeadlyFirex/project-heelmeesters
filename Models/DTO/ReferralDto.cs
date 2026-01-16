namespace project_heelmeesters.Server.Models.DTO;

public class ReferralDto
{
    public int Id { get; set; }
    public required string Description { get; set; }
    public DateTime? CreatedAt { get; set; }
    public required int TreatmentId { get; set; }
    public required int GeneralPractitionerId { get; set; }
    public required int PatientId { get; set; }
}
