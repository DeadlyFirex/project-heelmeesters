namespace project_heelmeesters.Server.Models.DTO;

public class PatientDto
{
    public required int Id { get; set; }
    public required DateTime DateOfBirth { get; set; }
    public required int userId { get; set; }
    public required int InsurerId { get; set; }
    public required int GeneralPractitionerId { get; set; }
}
