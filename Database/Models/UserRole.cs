using System.ComponentModel.DataAnnotations;
// ReSharper disable CollectionNeverUpdated.Global

namespace project_heelmeesters.Server.Database.Models;

public class UserRole
{
    [Key]
    public int Id { get; set; }
    
    [Required, MaxLength(100)]
    public required string Name { get; set; }
    
    [Required, MaxLength(250)]
    public required string Description { get; set; }
    
    [Required, MaxLength(4)]
    public required string Code { get; set; }
    
    public ICollection<User> Users { get; set; } = new HashSet<User>();
}
