namespace project_heelmeesters.Server.Models.DTO;

public class ImportDto
{
    public List<UserSeedDto> Users { get; set; } = new();
    public List<EmployeeSeedDto> Employees { get; set; } = new();
}