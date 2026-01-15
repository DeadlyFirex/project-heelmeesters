namespace project_heelmeesters.Server.Models.DTO;

public class EmployeeSeedDto
{
    public string BigNumber { get; set; } 
    public string UserEmail { get; set; } 
    public List<int> Specializations { get; set; } = new();
    public bool Active { get; set; }
}