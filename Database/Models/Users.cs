using System.ComponentModel.DataAnnotations;
using project_heelmeesters.Server.Database.Models.Join;

namespace project_heelmeesters.Server.Database.Models
{
    public class Users
    {
        [Key]
        public required int Id { get; set; }
        
        [Required, MaxLength(100)]
        public required string Name { get; set; }

        [Required, MaxLength(200)]
        public required string Email { get; set; }

        [Required, MaxLength(500)]
        public required string PasswordHash { get; set; } = string.Empty;

        [Required]
        public required DateTime BirthDate { get; set; }

        [MaxLength(50)]
        public string? Gender { get; set; }

        // Optional display role string (no longer the FK)
        [MaxLength(50)]
        public string Role { get; set; } = "patient";

        [MaxLength(50)]
        public string? BigNumber { get; set; }

        [MaxLength(100)]
        public string? Specialisme { get; set; }

        // Navigation: many\-to\-many
        public ICollection<UserUserRole> UserRoles { get; set; } = new List<UserUserRole>();
        public ICollection<UserUserSpecialism> UserSpecialisms { get; set; } = new List<UserUserSpecialism>();
    }
}