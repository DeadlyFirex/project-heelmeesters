namespace project_heelmeesters.Server.Models.DTO.Appointment
{
    public class AppointmentDto
    {
        public int Id { get; set; }
        public required int PatientId { get; set; }
        public required int DoctorId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string? Remark { get; set; } = string.Empty;
    }
}