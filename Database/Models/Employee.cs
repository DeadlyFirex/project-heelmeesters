using System.ComponentModel.DataAnnotations;
using project_heelmeesters.Server.Models.Abstract;

namespace project_heelmeesters.Server.Database.Models;

public class Employee : IUser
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
    
    [Required, MaxLength(11)]
    public required string BigNumber { get; set; }
    
    public ICollection<EmployeeRole> Roles { get; set; } = new HashSet<EmployeeRole>();
    public ICollection<EmployeeSpecialism> Specializations { get; set; } = new HashSet<EmployeeSpecialism>();
    
    public ICollection<Patient> Patients { get; set; } = new HashSet<Patient>(); 
    public ICollection<Referral> Referrals { get; set; } = new HashSet<Referral>();
    public ICollection<Appointment> Appointments { get; set; } = new HashSet<Appointment>();
    public ICollection<Declaration> Declarations { get; set; } = new HashSet<Declaration>();
}
