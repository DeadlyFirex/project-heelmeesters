using System.ComponentModel.DataAnnotations;
using project_heelmeesters.Server.Models.Abstract;

namespace project_heelmeesters.Server.Database.Models;

public class Patient : IUser
{
    // [Required, MaxLength(100)]
    // public required string FirstName { get; set; }
    //
    // [Required, MaxLength(100)]
    // public required string LastName { get; set; }
    //
    // [Required, MaxLength(200)]
    // public required string Email { get; set; }
    //
    // [Required, MaxLength(2)]
    // public required string Gender { get; set; }
    //
    // [Required, MaxLength(500)]
    // public required string PasswordHash { get; set; }
    //
    [Required]
    public required DateTime DateOfBirth { get; set; }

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