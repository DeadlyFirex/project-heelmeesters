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
        
        [Required]
        public required DateTime DateOfBirth { get; set; }
        
        [Required, MaxLength(500)]
        public required string PasswordHash { get; set; }

        [Required]
        [ForeignKey(nameof(Insurer))]
        public int InsurerId { get; set; }

        // Many-to-one relationship between Users and Insurer
        public Insurer Insurer { get; set; }
        
        // Many-to-many relationship between Users and UserRole
        public ICollection<UserRole> Roles { get; set; } = new HashSet<UserRole>();
        
        // Many-to-many relationship between Users and UserSpecialism
        public ICollection<UserSpecialism> Specializations { get; set; } = new HashSet<UserSpecialism>();

        [MaxLength(11)]
        // Employee specific field
        // BIG number for employees, always contains 11 digits
        public string? BigNumber { get; set; }
    }
}