namespace project_heelmeesters.Server.Models.DTO;

public class AppointmentDto
{
    public int Id { get; set; }
    public required int PatientId { get; set; }
    public required int SpecialistId { get; set; }
    public required DateTime StartTime { get; set; }
    public required DateTime EndTime { get; set; }
<<<<<<< HEAD:Models/DTO/Appointment/AppointmentDto.cs
    public string? Remark { get; set; } = string.Empty;
    public string? Result { get; set; } = string.Empty;
=======
    public string? Remark { get; set; }
>>>>>>> origin/development:Models/DTO/AppointmentDto.cs
}
