using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Models.Form;
public class AppointmentCreationForm
{
    [Required(ErrorMessage = "A start time is required.")]
    public required DateTime StartTime { get; set; }

    [Required(ErrorMessage = "A patient is required.")]
    public required int PatientId { get; set; }
    [Required(ErrorMessage = "A specialist is required.")]
    public required int SpecialistId { get; set; }
    [Required(ErrorMessage = "A referral is required.")]
    public required int ReferralId { get; set; }
    public string? Remark { get; set; }
}