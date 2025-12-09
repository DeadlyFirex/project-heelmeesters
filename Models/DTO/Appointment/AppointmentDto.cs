namespace project_heelmeesters.Server.Models.DTO.Appointment;

public class AppointmentDto
{
    public int Id { get; set; }
    public required int PatientId { get; set; }
    public required int DoctorId { get; set; }
    public required DateTime StartTime { get; set; }
    public required DateTime EndTime { get; set; }
    public string? Remark { get; set; } = string.Empty;

    public string? Result { get; set; } = string.Empty;
}
