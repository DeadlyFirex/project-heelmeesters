namespace project_heelmeesters.Server.Models.External;

public class DeclarationSubmissionExternalResponse
{
    public required string PolicyNumber { get; set; }
    public required string TreatmentCode { get; set; }
    public required decimal PaidCost { get; set; }
    public required decimal ReimbursedCost { get; set; }
    public required string Reason { get; set; }
}