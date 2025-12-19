namespace project_heelmeesters.Server.Models.Response;

public class DeclarationSubmitResponse
{
    public required int DeclarationId { get; set; }
    public required string Status { get; set; }
    public required List<DeclarationSubmitLineResponse> Lines { get; set; } = [];
}

public class DeclarationSubmitLineResponse
{
    public required string PolicyNumber { get; set; }
    public required string TreatmentCode { get; set; }
    public required decimal Cost { get; set; }
}

