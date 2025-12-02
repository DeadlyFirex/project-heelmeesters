namespace project_heelmeesters.Server.Models.Response;

public class UserAuthenticationResponse
{
    public int Id { get; set; }
    public string Email { get; set; } = null!;
    public string Token { get; set; } = null!;
}