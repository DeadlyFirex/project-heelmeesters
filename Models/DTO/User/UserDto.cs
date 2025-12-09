namespace project_heelmeesters.Server.Models.DTO.User;

public class UserDto
{
    public int Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public required string Gender { get; set; }
    public DateTime DateOfBirth { get; set; }
    public required string PasswordHash { get; set; }
    public required int InsurerId { get; set; }
    // ReSharper disable once CollectionNeverUpdated.Global
    public List<string> Roles { get; set; } = new();
    // ReSharper disable once CollectionNeverUpdated.Global
    public List<string> Specializations { get; set; } = new();
    public List<string> PatientReferrals { get; set; } = new();
    public List<string> GeneralPractitionerReferrals { get; set; } = new();
    public string? BigNumber { get; set; }
}
