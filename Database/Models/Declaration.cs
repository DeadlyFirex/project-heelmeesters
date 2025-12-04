using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Database.Models;

public class Declaration
{
    [Key]
    public int Id { get; set; }

    // Foreign key to the patient or user
    [Required]
    public required int PatientId { get; set; }

    // Foreign key to the appointment this declaration belongs to
    [Required]
    public required int AppointmentId { get; set; }

    // Foreign key to the specialist who performed the treatment
    [Required]
    public required int SpecialistId { get; set; }

    // Identifier or foreign key to the insurer
    [Required, MaxLength(100)]
    public required string InsurerIdentifier { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? SubmittedAt { get; set; }

    // Collection of the individual treatment lines for this declaration
    public ICollection<DeclarationLine> Lines { get; set; } = new HashSet<DeclarationLine>();
}