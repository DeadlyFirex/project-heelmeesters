namespace project_heelmeesters.Server.Models.Response;

public class AppointmentFetchResponse
{
    public required int Id { get; set; }
    public required DateTime start { get; set; }
    public required DateTime end { get; set; }
    public required int PatientId { get; set; }
    public required string PatientName { get; set; }
    public required int SpecialistId { get; set; }
    public required string SpecialistName { get; set; }
    public required int ReferralId { get; set; }
    public required string ReferralDescription { get; set; }
    public required string TreatmentDescription { get; set; }
    public string? Remark { get; set; }
}
