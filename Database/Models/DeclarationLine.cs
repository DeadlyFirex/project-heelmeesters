using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Database.Models;

public class DeclarationLine
{
    [Key]
    public int Id { get; set; }

    // Foreign key to the parent declaration
    [Required]
    public required int DeclarationId { get; set; }

    // Navigation property
    public Declaration? Declaration { get; set; }

    [Required, MaxLength(1000)]
    public required string Description { get; set; }
  
}