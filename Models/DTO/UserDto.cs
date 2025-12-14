using project_heelmeesters.Server.Models.Enums;

namespace project_heelmeesters.Server.Models.DTO;

public class UserDto
{
    public required int Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public required int Gender { get; set; }
    public required string PasswordHash { get; set; }
    public required List<int> Roles { get; set; }
}