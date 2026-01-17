namespace project_heelmeesters.Server.Models.DTO;

public class ImportDto
{
    public required List<UserSeedDto> Users { get; set; } 
    public required List<EmployeeSeedDto> Employees { get; set; }
}