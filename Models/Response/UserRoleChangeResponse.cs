namespace project_heelmeesters.Server.Models.Response;

public class UserRoleChangeResponse
{
    public int Id { get; set; }
    public string Email { get; set; } = null!;
    public required List<string> Roles { get; set; } = null!;
}