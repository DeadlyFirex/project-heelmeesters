using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Downstream.Database.Models;

public class Declaration
{
    [Key]
    public int Id { get; set; }

    [MaxLength(50), Required]
    public required string PolicyNumber { get; set; }
    
    [MaxLength(50), Required]
    public required string TreatmentCode { get; set; }
    
    public required double SubmittedCost { get; set; }
    public required double CoveredCost { get; set; }

    [MaxLength(2000), Required]
    public required string Remark { get; set; }
    
    public required DateTime SubmissionDate { get; set; }
}