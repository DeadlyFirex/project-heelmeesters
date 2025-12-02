using project_heelmeesters.Server.Modules;
using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Database.Models;

public class Declaration
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public required string DeclarationNumber { get; set; }

    public int PatientId { get; set; }       // FK to Patient/User
    public int ReferralId { get; set; }      // FK to Referral (required)
    public int AppointmentId { get; set; }   // FK to Appointment

    [Required, MaxLength(100)]
    public required string InsurancePolicyNumber { get; set; } // Policy number

    public DeclarationStatus Status { get; set; } = DeclarationStatus.Draft;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? SubmittedAt { get; set; }
    public DateTime? LastStatusUpdateAt { get; set; }

    [MaxLength(50)]
    public string? InsurerResponseCode { get; set; }

    [MaxLength(500)]
    public string? InsurerResponseDescription { get; set; }

    public ICollection<DeclarationLine> Lines { get; set; } = new List<DeclarationLine>();
}