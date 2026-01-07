namespace project_heelmeesters.Server.Models.Response;

public class EmployeeSpecialismPatchResponse
{
    public int Id { get; set; }
    public required List<string> Specializations { get; set; } = null!;
}