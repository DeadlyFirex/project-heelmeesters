namespace project_heelmeesters.Server.Models.DTO;

public class UserSeedDto
{
    public required string FirstName { get; set; } 
    public required string LastName { get; set; } 
    public required string Email { get; set; } 
    public int Gender { get; set; }
    public required string Password { get; set; } 
    public required List<int> Roles { get; set; }
}