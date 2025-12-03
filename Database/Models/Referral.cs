using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Database.Models
{
    public class Referral
    {

        [Key]
        public int Id { get; set; }

        [Required, MaxLength(10)]
        public required string ReferralCode { get; set; }

        [Required, MaxLength(5)]
        public required string TreatmentId { get; set; }
        public required Treatment Treatment { get; set; }

        [Required, MaxLength(250)]
        public required string Description { get; set; }

        [Required]
        public required DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public required int GeneralPractitionerId { get; set; }
        public required User GeneralPractitioner { get; set; }

        [Required]
        public required int PatientId { get; set; }
        public required User Patient { get; set; }
    }
}
