using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Models.Response;

public class ReferralFetchResponse
{
    public required int Id { get; set; }
    public required string Description { get; set; }
    public required DateTime CreatedAt { get; set; }
    public required int PatientId { get; set; }
    public required int GeneralPractitionerId { get; set; }
    public required int TreatmentId { get; set; }
    public required int SpecialismId { get; set; }
    public required int? AppointmentId { get; set; }
}