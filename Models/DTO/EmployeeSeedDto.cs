namespace project_heelmeesters.Server.Models.DTO;

public class EmployeeSeedDto
{
    public required string BigNumber { get; set; } 
    public required string UserEmail { get; set; } 
    public required List<int> Specializations { get; set; }
    public required bool Active { get; set; }
}