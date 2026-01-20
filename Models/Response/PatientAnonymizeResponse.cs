namespace project_heelmeesters.Server.Models.Response;

public class PatientAnonymizeResponse
{
    public required int PatientId { get; set; }
    public required int UserId { get; set; }
    public required string Message { get; set; }
}
