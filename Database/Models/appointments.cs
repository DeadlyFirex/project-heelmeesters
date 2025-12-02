using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Database.Models
{
    public class Appointments
    {
        [Key]
        public required int Id { get; set; }

        public required int PatientId { get; set; }
        public Users Patient { get; set; } = null!;

        public required int DoctorId { get; set; }
        public Users Doctor { get; set; } = null!;
        
        [Required]
        public required DateTime StartTime { get; set; }

        [Required]
        public required DateTime EndTime { get; set; }

        [MaxLength(1000)]
        public string Reason { get; set; } = string.Empty;

        // doorverwijzing ook toevoegen
    }
}