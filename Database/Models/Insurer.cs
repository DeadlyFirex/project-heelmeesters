using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Database.Models;

public class Insurer
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public required string Name { get; set; }
    
    [Required, Phone, MaxLength(20)]
    public required string PhoneNumber { get; set; }
    
    [Required, EmailAddress, MaxLength(500)]
    public required string Email { get; set; }
    
    public ICollection<Patient> Patients { get; set; } = new HashSet<Patient>();
    public ICollection<Declaration> Declarations { get; set; } = new HashSet<Declaration>();
}
