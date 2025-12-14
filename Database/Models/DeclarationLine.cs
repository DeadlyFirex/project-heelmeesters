using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Database.Models;

public class DeclarationLine
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public required int TreatmentId { get; set; }
    public Treatment? Treatment { get; set; }
    
    [Required]
    public required int DeclarationId { get; set; }
    public Declaration? Declaration { get; set; }

    [Required, MaxLength(1000)]
    public required string Description { get; set; }
}