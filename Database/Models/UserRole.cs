using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Database.Models
{
    public class UserRole
    {
        [Key]
        public required int Id { get; set; }
        
        [Required, MaxLength(100)]
        public required string Name { get; set; }
        
        [Required, MaxLength(250)]
        public required string Description { get; set; }
        
        [Required, MaxLength(4)]
        public required string Code { get; set; }

        [Required] 
        public required bool Employee { get; set; } = false;
        
        // Many-to-many relationship between UserRole and User
        public ICollection<User> Users { get; set; } = new HashSet<User>();
    }
}