using project_heelmeesters.Server.Models.Abstract;

namespace project_heelmeesters.Server.Models.DTO;

public class PatientDto : IUserDto
{
    public int Id { get; set; }
    // public required string FirstName { get; set; }
    // public required string LastName { get; set; }
    // public required string Email { get; set; }
    // public required string Gender { get; set; }
    // public required string PasswordHash { get; set; }
    public required DateTime DateOfBirth { get; set; }
    public required int InsurerId { get; set; }
    public required int GeneralPractitionerId { get; set; }
}
