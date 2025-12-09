using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Database.Models
{
    public class UserSpecialism
    {
        [Key]
        public int Id { get; set; }
        
        [Required, MaxLength(100)]
        public required string Name { get; set; }
        
        [Required, MaxLength(250)]
        public required string Description { get; set; }

        [Required, MaxLength(4)]
        public required string Code { get; set; }
        
        // Many-to-many relationship between UserSpecialism and User
        public ICollection<User> Users { get; set; } = new HashSet<User>();

        // One-to-many relationship between UserSpecialism and Treatments
        public ICollection<Treatment> Treatments { get; set; } = new HashSet<Treatment>();
    }
}