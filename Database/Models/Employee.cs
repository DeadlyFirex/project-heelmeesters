using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Database.Models;

public class Employee
{
    [Key]
    public int Id { get; set; }
    
    [Required, MaxLength(11)]
    public required string BigNumber { get; set; }
    
    [Required]
    public required int UserId { get; set; }
    public User? User { get; set; }
    
    public ICollection<EmployeeSpecialism> Specializations { get; set; } = new HashSet<EmployeeSpecialism>();
    
    [Required]
    public required bool Active { get; set; }
    
    public ICollection<Patient> Patients { get; set; } = new HashSet<Patient>(); 
    public ICollection<Referral> Referrals { get; set; } = new HashSet<Referral>();
    public ICollection<Appointment> Appointments { get; set; } = new HashSet<Appointment>();
    public ICollection<Declaration> Declarations { get; set; } = new HashSet<Declaration>();
    public ICollection<MedicalRecord> MedicalRecords { get; set; } = new HashSet<MedicalRecord>();
    public ICollection<Treatment> Treatments { get; set; } = new HashSet<Treatment>();
}
