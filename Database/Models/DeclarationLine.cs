using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace project_heelmeesters.Server.Database.Models;

public class DeclarationLine
{
    [Key]
    public int Id { get; set; }

    // Foreign key to the parent declaration
    public int DeclarationId { get; set; }

    // Navigation property
    public Declaration Declaration { get; set; } = null!;

    [Required, MaxLength(50)]
    public string TreatmentCode { get; set; } = string.Empty;

    [Required, MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    // Monetary amount for this specific treatment
    public decimal TreatmentAmount { get; set; }
}