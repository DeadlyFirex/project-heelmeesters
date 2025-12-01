using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.DTOs
{
    public class RegisterUserDto
    {
        [Required, EmailAddress]
        public string Email { get; set; } = null!;

        [Required, MinLength(6)]
        public string Password { get; set; } = null!;

        [Required]
        public DateOnly BirthDate { get; set; }

        [Required]
        public string Gender { get; set; } = null!;

        [Required]
        public string Role { get; set; } = null!;

        public string? BigNumber { get; set; }
        public string? Specialisme { get; set; }
        public string? HuisartsNaam { get; set; }
    }
}
