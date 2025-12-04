using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Database.Models
{
    public class Treatment
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(5)]
        public required string TreatmentCode { get; set; }

        [Required]
        public required int SpecialismId { get; set; }
        public UserSpecialism Specialism { get; set; }

        [Required, MaxLength(250)]
        public required string Description { get; set; }

        // Duration in 15-minute increments
        [Required]
        public required int Duration { get; set; }

        [Required]
        public required decimal Cost { get; set; }
    }
}
