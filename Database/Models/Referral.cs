using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Database.Models
{
    public class Referral
    {

        [Key]
        public int Id { get; set; }

        // One-to-many relationship between Treatment and Referrals
        [Required]
        public required int TreatmentId { get; set; }
        public Treatment Treatment { get; set; }

        [Required, MaxLength(250)]
        public required string Description { get; set; }

        [Required]
        public required DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // One-to-many relationship between General Practitioner (User) and Referrals
        [Required]
        public required int GeneralPractitionerId { get; set; }
        public User GeneralPractitioner { get; set; }

        // One-to-many relationship between Patient (User) and Referrals
        [Required]
        public required int PatientId { get; set; }
        public User Patient { get; set; }
    }
}
