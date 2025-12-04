using System.ComponentModel.DataAnnotations;
using project_heelmeesters.Server.Modules;

namespace project_heelmeesters.Server.Database.Models;

public class Declaration
{
    [Key]
    public int Id { get; set; }

    // Foreign key to the patient or user
    public int PatientId { get; set; }

    // Foreign key to the appointment this declaration belongs to
    public int AppointmentId { get; set; }

    // Foreign key to the specialist who performed the treatment
    public int SpecialistId { get; set; }

    // Identifier or foreign key to the insurer
    [Required, MaxLength(100)]
    public string InsurerIdentifier { get; set; } = default!;

    public DeclarationStatus Status { get; set; } = DeclarationStatus.ReadyToSubmit;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? SubmittedAt { get; set; }

    // Child collection with the individual treatment parts of this declaration
    public ICollection<DeclarationLine> Lines { get; set; } = new List<DeclarationLine>();
}