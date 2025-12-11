using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Database.Models;

public class User
{
    [Key]
    public int Id { get; set; }
    
    [Required, MaxLength(100)]
    public required string FirstName { get; set; }
    
    [Required, MaxLength(100)]
    public required string LastName { get; set; }
    
    [Required, MaxLength(200)]
    public required string Email { get; set; }
    
    [Required, MaxLength(2)]
    public required string Gender { get; set; }
    
    [Required, MaxLength(500)]
    public required string PasswordHash { get; set; }
    
    public Patient? Patient { get; set; }
    public Employee? Employee { get; set; }
    
    public ICollection<Audit> Audits { get; set; } = new HashSet<Audit>();
}