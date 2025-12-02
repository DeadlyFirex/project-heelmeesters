using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Database.Models
{
    public class Appointments
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int PatientId { get; set; }
        public User? Patient { get; set; }
        
        [Required]
        public int DoctorId { get; set; }
        public User? Doctor { get; set; }
        
        [Required]
        public required DateTime StartTime { get; set; }

        [Required]
        public required DateTime EndTime { get; set; }

        [MaxLength(1000)]
        public string Reason { get; set; } = string.Empty;

        // doorverwijzing ook toevoegen
    }
}