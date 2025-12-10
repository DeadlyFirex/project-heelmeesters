using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Database.Models;

public class Treatment
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(5)]
    public required string Code { get; set; }

    [Required]
    public required int SpecialismId { get; set; }
    public EmployeeSpecialism? Specialism { get; set; }

    [Required, MaxLength(250)]
    public required string Description { get; set; }
    
    [Required]
    public required int Duration { get; set; }
    [Required]
    public required decimal Cost { get; set; }
    
    public ICollection<Referral> Referrals { get; set; } = new HashSet<Referral>();
    public ICollection<DeclarationLine> Lines { get; set; } = new HashSet<DeclarationLine>(); 
}
