using System.ComponentModel.DataAnnotations;
using project_heelmeesters.Server.Database.Models.Join;

namespace project_heelmeesters.Server.Database.Models
{
    public class UserRoles
    {
        [Key]
        public required int Id { get; set; }
        
        [Required, MaxLength(100)]
        public required string Name { get; set; }

        [Required]
        public required bool Employee { get; set; }

        // Navigation: many\-to\-many
        public ICollection<UserUserRole> UserUsers { get; set; } = new List<UserUserRole>();
    }
}