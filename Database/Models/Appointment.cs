using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Database.Models;

public class Appointments
{
    [Key]
    public int Id { get; set; }

    [Required]
    public required int PatientId { get; set; }
    [Required]
    public required User Patient { get; set; }
    
    [Required]
    public required int DoctorId { get; set; }
    [Required]
    public required User? Doctor { get; set; }
    
    [Required]
    public required DateTime StartTime { get; set; }

    [Required]
    public required DateTime EndTime { get; set; }

    [MaxLength(1000)]
    public string? Remark { get; set; } = string.Empty;
}