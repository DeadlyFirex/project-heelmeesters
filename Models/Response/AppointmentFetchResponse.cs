using project_heelmeesters.Server.Models.Enums;

namespace project_heelmeesters.Server.Models.Response;

public class AppointmentFetchResponse
{
    public required int Id { get; set; }
    public required int PatientId { get; set; }
    public required int SpecialistId { get; set; }
    public required int ReferralId { get; set; }
    public required DateTime StartTime { get; set; }
    public required DateTime EndTime { get; set; }
    public required string? Remark { get; set; }
    public required string? Result { get; set; }
    public required AppointmentStatusEnum Status { get; set; }
    public ReferralFetchResponse? Referral { get; set; }
    public PatientFetchResponse? Patient { get; set; }
}
