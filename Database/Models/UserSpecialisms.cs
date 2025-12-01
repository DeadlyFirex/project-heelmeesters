using System.ComponentModel.DataAnnotations;
using project_heelmeesters.Server.Database.Models.Join;

namespace project_heelmeesters.Server.Database.Models
{
    public class UsersSpecialisms
    {
        [Key]
        public required int Id { get; set; }
        
        [Required, MaxLength(100)]
        public required string Name { get; set; }

        [Required, MaxLength(100)]
        public required string Code { get; set; }

        // Navigation: many\-to\-many
        public ICollection<UserUserSpecialism> UserUsers { get; set; } = new List<UserUserSpecialism>();
    }
}