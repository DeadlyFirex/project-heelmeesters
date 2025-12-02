using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace project_heelmeesters.Server.Database.Models;

public class DeclarationLine
{
    public int Id { get; set; }

    public int DeclarationId { get; set; }

    public required Declaration Declaration { get; set; }

    [Required, MaxLength(50)]
    public required string TreatmentCode { get; set; } // Care/treatment code

    [Required, MaxLength(200)]
    public required string Description { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    public DateTime ServiceDate { get; set; } // Date the service was delivered
}