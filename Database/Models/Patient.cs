using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Database.Models;

public class Patient
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public required DateTime DateOfBirth { get; set; }
    
    [Required]
    public required int userId { get; set; }
    public User? User { get; set; }

    [Required]
    public required int InsurerId { get; set; }
    public Insurer Insurer { get; set; } = null!;
    
    [Required]
    public required int GeneralPractitionerId { get; set; }
    public Employee GeneralPractitioner { get; set; } = null!;
    
    public ICollection<Referral> Referrals { get; set; } = new HashSet<Referral>();
    public ICollection<Appointment> Appointments { get; set; } = new HashSet<Appointment>();
    public ICollection<Declaration> Declarations { get; set; } = new HashSet<Declaration>();
}