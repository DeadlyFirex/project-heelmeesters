namespace project_heelmeesters.Downstream.Models.Response;

public class InsurerDeclarationResponse
{
    public string PolicyNumber { get; set; } = default!;
    public string TreatmentCode { get; set; } = default!;
    public decimal PaidCost { get; set; }
    public decimal ReimbursedCost { get; set; }
    public string Reason { get; set; } = default!;
}