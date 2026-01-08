namespace project_heelmeesters.Server.Models.Response;

public class DeclarationSubmissionResponse
{
    public required int Id { get; set; }
    public required string Status { get; set; }
    public required List<DeclarationLineSubmissionResponse > Lines { get; set; } = [];
}