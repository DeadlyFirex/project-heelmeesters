using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace project_heelmeesters.Server.Database.Models
{
    public class Users
    {
        [Key]
        public required int Id { get; set; }

        [Required, MaxLength(200)]
        public required string Email { get; set; }

        [Required]
        public required string PasswordHash { get; set; } = string.Empty;

        [Required]
        public required DateTime BirthDate { get; set; } // Patient verplicht, anderen optioneel

        [MaxLength(50)]
        public string? Gender { get; set; }

        [Required, MaxLength(50)]
        public string Role { get; set; } = "patient";

        [MaxLength(50)]
        public string? BigNumber { get; set; }

        [MaxLength(100)]
        public string? Specialisme { get; set; }
        
        [MaxLength(100)]
        public string? HuisartsNaam { get; set; }

        public bool EmailVerified { get; set; } = false;
    }
}
