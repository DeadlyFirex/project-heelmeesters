using System.ComponentModel.DataAnnotations;
using project_heelmeesters.Server.Models.Enums;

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
    public required UserGenderEnum UserGenderEnum { get; set; }
    
    [Required, MaxLength(500)]
    public required string PasswordHash { get; set; }
    
    public ICollection<UserRole> Roles { get; set; } = new HashSet<UserRole>();
    
    public Patient? Patient { get; set; }
    public Employee? Employee { get; set; }
    
    public ICollection<Audit> Audits { get; set; } = new HashSet<Audit>();
}