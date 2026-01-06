namespace project_heelmeesters.Server.Models.Response;

public class DeclarationSubmissionResponse
{
    public required int DeclarationId { get; set; }
    public required string Status { get; set; }
    public required List<DeclarationLineSubmissionResponse > Lines { get; set; } = [];
}