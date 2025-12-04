using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Database.Models
{
    public class Insurer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public required string Name { get; set; }

        [Required]
        [Phone]
        [MaxLength(20)]
        public required string PhoneNumber { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(320)]
        public required string Email { get; set; }

        // One-to-many relationship between Insurer and Users
        public ICollection<User> Users { get; set; } = new HashSet<User>();
    }
}
