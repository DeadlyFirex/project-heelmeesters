using project_heelmeesters.Server.Models.Enums;

namespace project_heelmeesters.Server.Models.DTO;

public class AppointmentDto
{
    public int Id { get; set; }
    public required int PatientId { get; set; }
    public required int SpecialistId { get; set; }
    public required int ReferralId { get; set; }
    public required DateTime StartTime { get; set; }
    public required DateTime EndTime { get; set; }
    public string? Remark { get; set; }
    public string? Result { get; set; } = string.Empty;
    public AppointmentStatusEnum Status { get; set; }

}
