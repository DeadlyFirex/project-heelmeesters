namespace project_heelmeesters.Downstream.Models.Form;

public class DeclarationSubmissionForm
{
    public required string PolicyNumber { get; set; }
    public required string TreatmentCode { get; set; }
    public required decimal Cost { get; set; }
}