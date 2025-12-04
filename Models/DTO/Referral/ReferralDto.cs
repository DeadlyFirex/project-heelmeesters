namespace project_heelmeesters.Server.Models.DTO.Referral
{
    public class ReferralDto
    {
        public int Id { get; set; }
        public required string ReferralCode { get; set; }
        public required int TreatmentId { get; set; }
        public required string Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public required int GeneralPractitionerId { get; set; }
        public required int PatientId { get; set; }
    }
}
