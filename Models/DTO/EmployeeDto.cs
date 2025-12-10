using project_heelmeesters.Server.Models.Abstract;

namespace project_heelmeesters.Server.Models.DTO;

public class EmployeeDto : IUserDto
{
    public int Id { get; set; }
    // public required string FirstName { get; set; }
    // public required string LastName { get; set; }
    // public required string Email { get; set; }
    // public required string Gender { get; set; }
    // public required string PasswordHash { get; set; }
    public required string BigNumber { get; set; }
    // ReSharper disable once CollectionNeverUpdated.Global
    public List<string> Roles { get; set; } = new();
    // ReSharper disable once CollectionNeverUpdated.Global
    public List<string> Specializations { get; set; } = new();

}
