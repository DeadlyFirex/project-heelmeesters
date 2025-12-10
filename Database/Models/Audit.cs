using System.ComponentModel.DataAnnotations;
using project_heelmeesters.Server.Models.Abstract;
using project_heelmeesters.Server.Models.Enums;

namespace project_heelmeesters.Server.Database.Models;

public class Audit
{
    [Key]
    public int Id { get; set; }
    
    public int? UserId { get; set; }
    // public IUser? User { get; set; }
    public IUser? User { get; set; }

    [Required]
    public required DateTime CreatedAt { get; set; }
    
    [Required]
    public required AuditType Type { get; set; }

    [Required, MaxLength(5000)]
    public required string Details { get; set; }
}
