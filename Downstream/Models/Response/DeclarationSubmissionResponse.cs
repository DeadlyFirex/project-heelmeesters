namespace project_heelmeesters.Downstream.Models.Response;

public class DeclarationSubmissionResponse
{
    public required string PolicyNumber { get; set; }
    public required string TreatmentCode { get; set; }
    public required decimal PaidCost { get; set; }
    public required decimal ReimbursedCost { get; set; }
    public required string Reason { get; set; }
}