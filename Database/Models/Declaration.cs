using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Database.Models;

public class Declaration
{
    [Key]
    public int Id { get; set; }

    [Required]
    public required int PatientId { get; set; }

    [Required]
    public required Patient Patient { get; set; }

    [Required]
    public required int SpecialistId { get; set; }

    [Required]
    public required Employee Specialist { get; set; }

    [Required]
    public required int InsurerId { get; set; }

    [Required]
    public required Insurer Insurer { get; set; }

    [Required]
    public required DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public required DateTime? SubmittedAt { get; set; }
    public ICollection<DeclarationLine> Lines { get; set; } = new HashSet<DeclarationLine>();
}