using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Models.Form
{
    public class AppointmentUpdateForm
    {
        [Required(ErrorMessage = "A start time is required.")]
        public required DateTime StartTime { get; set; }
        public string? Remark { get; set; }
    }
}