using System.ComponentModel.DataAnnotations;
using project_heelmeesters.Server.Models.Enums;


namespace project_heelmeesters.Server.Database.Models;

public class Declaration
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public required int PatientId { get; set; }
    public Patient? Patient { get; set; }
    
    [Required]
    public required int AppointmentId { get; set; }
    public Appointment? Appointment { get; set; }
    
    [Required]
    public required int SpecialistId { get; set; }
    public Employee? Specialist { get; set; }
    
    [Required]
    public required int InsurerId { get; set; }
    public Insurer? Insurer { get; set; }

    [Required]
    public required string Status { get; set; } = DeclarationStatus.NotSubmitted;

    [Required]
    public required DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? SubmittedAt { get; set; }
    
    public ICollection<DeclarationLine> Lines { get; set; } = new HashSet<DeclarationLine>();
}