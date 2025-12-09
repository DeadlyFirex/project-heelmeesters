using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace project_heelmeesters.Server.Database.Models
{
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
        
        // not required for employees, required for patients
        public DateTime DateOfBirth { get; set; }
        
        [Required, MaxLength(500)]
        public required string PasswordHash { get; set; }

        [Required]
        public required int InsurerId { get; set; }

        // Many-to-one relationship between Users and Insurer
        public Insurer Insurer { get; set; } = null!;
        
        // Many-to-many relationship between Users and UserRole
        public ICollection<UserRole> Roles { get; set; } = new HashSet<UserRole>();
        
        // Many-to-many relationship between Users and UserSpecialism
        public ICollection<UserSpecialism> Specializations { get; set; } = new HashSet<UserSpecialism>();
        public ICollection<AuditTrail> AuditTrails { get; set; } = new HashSet<AuditTrail>();
        //optional but to later get all patients for GP
        public ICollection<User> Patients { get; set; } = new HashSet<User>(); 

        // One-to-many relationship between User and Referrals (patient)
        public ICollection<Referral> PatientReferrals { get; set; } = new HashSet<Referral>();

        // One-to-many relationship between User and Referrals (general practitioner)
        public ICollection<Referral> GeneralPractitionerReferrals { get; set; } = new HashSet<Referral>();

        [MaxLength(11)]
        // Employee specific field
        // BIG number for employees, always contains 11 digits
        public string? BigNumber { get; set; }

        // Self-referencing relationship
        [ForeignKey("GeneralPracticerId")]
        public User? GeneralPracticer { get; set; } // optional huisarts

        public int? GeneralPracticerId { get; set; } // FK to User.Id
    }
}