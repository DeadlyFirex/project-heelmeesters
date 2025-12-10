namespace project_heelmeesters.Server.Models.DTO;

public class EmployeeDto
{
    public required int Id { get; set; }
    public required string BigNumber { get; set; }
    public required int UserId { get; set; }
    // ReSharper disable once CollectionNeverUpdated.Global
    public List<string> Roles { get; set; } = new();
    // ReSharper disable once CollectionNeverUpdated.Global
    public List<string> Specializations { get; set; } = new();

}
