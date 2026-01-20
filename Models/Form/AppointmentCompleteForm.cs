using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Models.Form;

public class AppointmentCompleteForm
{
    [MaxLength(1000, ErrorMessage = "Result cannot exceed 1000 characters.")]
    public string? Result { get; set; }
}
