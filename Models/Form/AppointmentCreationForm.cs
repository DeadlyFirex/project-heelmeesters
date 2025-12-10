using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Models.Form;
public class AppointmentCreationForm
{
    [Required(ErrorMessage = "A start time is required.")]
    public required DateTime StartTime { get; set; }
    [Required(ErrorMessage = "An end time is required.")]
    public required DateTime EndTime { get; set; }
    [Required(ErrorMessage = "A patient is required.")]
    public required int PatientId { get; set; }
    [Required(ErrorMessage = "A specialist is required.")]
    public required int SpecialistId { get; set; }
    public string? Remark { get; set; }
}