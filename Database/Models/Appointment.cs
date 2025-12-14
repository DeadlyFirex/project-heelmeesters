using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Database.Models;

public class Appointment
{
    [Key]
    public int Id { get; set; }

    [Required]
    public required int PatientId { get; set; }
    public Patient? Patient { get; set; }

    [Required]
    public required int SpecialistId { get; set; }
    public Employee? Specialist { get; set; }

    [Required]
    public required int ReferralId { get; set; }
    public Referral? Referral { get; set; }

    [Required]
    public required DateTime StartTime { get; set; }

    [Required]
    public required DateTime EndTime { get; set; }

    [MaxLength(1000)]
    public string? Remark { get; set; }

    [MaxLength(1000)]
    public string? Result { get; set; } = string.Empty;

    public ICollection<Declaration> Declarations { get; set; } = new HashSet<Declaration>();
}