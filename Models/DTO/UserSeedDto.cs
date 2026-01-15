namespace project_heelmeesters.Server.Models.DTO;

public class UserSeedDto
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public int Gender { get; set; }
    public string Password { get; set; } = "";
    public List<int> Roles { get; set; } = new();
}