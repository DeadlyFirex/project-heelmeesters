using project_heelmeesters.Server.Database.Models;
using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Database.Models
{
    public class AuditTrail
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime Timestamp { get; set; }

        public int? UserId { get; set; }
        public User? User { get; set; }

        [Required, MaxLength(50)]
        public string ActionType { get; set; } = null!; //update, delete, create, login, etc.

        [Required, MaxLength(100)]
        public string EntityName { get; set; } = null!;

        [Required]
        public string EntityId { get; set; } = null!;

        public string? OldValues { get; set; } //json if needed
        public string? NewValues { get; set; } //json if needed

        [MaxLength(200)]
        public string? Notes { get; set; }  // failed login etc.
    }
}