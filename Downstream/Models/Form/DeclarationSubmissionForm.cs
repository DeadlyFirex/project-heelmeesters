namespace project_heelmeesters.Downstream.Models.DTO;

public class DeclarationSubmissionForm
{
    public string PolicyNumber { get; set; } = default!;
    public string TreatmentCode { get; set; } = default!;
    public decimal Cost { get; set; }
}