using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Database.Models
{
    public class Referral
    {

        [Key]
        public int Id { get; set; }

        [Required, MaxLength(10)]
        public required string ReferralCode { get; set; }

        // One-to-many relationship between Treatment and Referrals
        [Required, MaxLength(5)]
        public required int TreatmentId { get; set; }

        [Required, MaxLength(250)]
        public required string Description { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // One-to-many relationship between General Practitioner (User) and Referrals
        [Required]
        public required int GeneralPractitionerId { get; set; }

        // One-to-many relationship between Patient (User) and Referrals
        [Required]
        public required int PatientId { get; set; }
    }
}
