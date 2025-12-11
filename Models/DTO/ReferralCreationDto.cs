namespace project_heelmeesters.Server.Models.DTO;
using System.ComponentModel.DataAnnotations;

public class ReferralCreationRequest
{
    [Required]
    public int? PatientId { get; set; }
    [Required]
    public int? SpecialismId { get; set; }
    [Required]
    public required string Reason { get; set; } 
}