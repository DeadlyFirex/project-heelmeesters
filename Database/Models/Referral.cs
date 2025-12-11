using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Database.Models;

public class Referral
{
    [Key]
    public int Id { get; set; }
    
    [Required, MaxLength(250)]
    public required string Description { get; set; }
    [Required]              
    public required DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    [Required]
    public required int SpecialismId { get; set; }
    public EmployeeSpecialism? Specialism { get; set; }
    
    [Required]
    public required int TreatmentId { get; set; }
    public Treatment? Treatment { get; set; }
    
    [Required]
    public required int GeneralPractitionerId { get; set; }
    public Employee? GeneralPractitioner { get; set; }
    
    [Required]
    public required int PatientId { get; set; }
    public Patient? Patient { get; set; }
}