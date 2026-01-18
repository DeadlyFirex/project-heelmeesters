namespace project_heelmeesters.Server.Models.Response;

public class UserRolePatchResponse
{
    public required int Id { get; set; }
    public required string Email { get; set; }
    public required List<string> Roles { get; set; }
}