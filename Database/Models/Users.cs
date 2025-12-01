using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace project_heelmeesters.Server.Database.Models
{
    public class Users
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; } // ❗NIET required — EF genereert deze

        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        public string PasswordHash { get; set; } = null!;

        [Required]
        public DateOnly BirthDate { get; set; }

        [Required]
        public string Gender { get; set; } = null!;

        // Rollen: "Patient", "Huisarts", "Specialist"
        [Required]
        public string Role { get; set; } = "Patient";

        // Optioneel
        public string? BigNumber { get; set; }

        public string? Specialisme { get; set; }

        public string? HuisartsNaam { get; set; }

        [Required]
        public bool EmailVerified { get; set; } = false;
    }
}
