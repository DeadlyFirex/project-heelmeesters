using System.ComponentModel.DataAnnotations;
using project_heelmeesters.Server.Database.Models;
// ReSharper disable CollectionNeverUpdated.Global

namespace project_heelmeesters.Server.Models.Abstract;

public abstract class IUser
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
    
    public ICollection<Audit> Audits { get; set; } = new HashSet<Audit>();
}