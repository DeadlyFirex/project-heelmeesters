namespace project_heelmeesters.Server.Models.Response;

public class PatientFetchResponse
{
    public required int Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public required int Gender { get; set; }
    public required DateTime DateOfBirth { get; set; }
    public required int UserId { get; set; }
    public required int InsurerId { get; set; }
    public required int GeneralPractitionerId { get; set; }
}