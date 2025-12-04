using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace project_heelmeesters.Server.Database.Models;

public class DeclarationLine
{
    [Key]
    public int Id { get; set; }

    // Foreign key to the parent declaration
    [Required]
    public required int DeclarationId { get; set; }

    [ForeignKey(nameof(DeclarationId))]
    public required Declaration Declaration { get; set; }

    [Required, MaxLength(50)]
    public required string TreatmentCode { get; set; }

    [Required, MaxLength(1000)]
    public required string Description { get; set; }

    // Monetary amount for this specific treatment
    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal TreatmentAmount { get; set; }
}