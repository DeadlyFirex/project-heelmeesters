namespace project_heelmeesters.Server.Database.DTO;

public class UserDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Gender { get; set; } = null!;
    public DateTime DateOfBirth { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = new();
    public List<string> Specializations { get; set; } = new();
    public string? BigNumber { get; set; }
}

public class UserSafeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Gender { get; set; } = null!;
    public DateTime DateOfBirth { get; set; }
    public List<string> Roles { get; set; } = new();
    public List<string> Specializations { get; set; } = new();
    public string? BigNumber { get; set; }
}
