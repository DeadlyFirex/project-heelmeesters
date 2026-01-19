namespace project_heelmeesters.Server.Models.DTO;

public class EmployeeDto
{
    public required int Id { get; set; }
    public required string BigNumber { get; set; }
    public required int UserId { get; set; }
    // ReSharper disable once CollectionNeverUpdated.Global
    public List<int> Roles { get; set; } = new();
    // ReSharper disable once CollectionNeverUpdated.Global
    public List<int> Specializations { get; set; } = new();
    public required bool Active { get; set; }
}
