using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Database.Models
{
    public class MedicalRecord
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public required int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        [Required]
        public required int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        [Required]
        public required DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string? Diagnoses { get; set; }
        public string? MedicalReports { get; set; }
        public string? Description { get; set; }

        public ICollection<Treatment> Treatments { get; set; } = new HashSet<Treatment>();
    }
}
