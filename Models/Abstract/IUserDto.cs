namespace project_heelmeesters.Server.Models.Abstract;

public abstract class IUserDto
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public required string Gender { get; set; }
    public required string PasswordHash { get; set; }
}