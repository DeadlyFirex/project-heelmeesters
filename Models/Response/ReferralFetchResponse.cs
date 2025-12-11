using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Models.Response;

public class ReferralFetchResponse
{
    public required int Id { get; set; }
    public required string Description { get; set; }
    public required DateTime CreatedAt { get; set; }
    // Seeder werkt bij mij niet of ik weet het gewoon niet dus daarom "?"
    public int? PatientId { get; set; }
    public int? SpecialismId { get; set; }
    public int? GeneralPractitionerId { get; set; }
    public int? TreatmentId { get; set; }
}