namespace project_heelmeesters.Server.Models.DTO;

public class InsurerDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string PhoneNumber { get; set; }
    public required string Email { get; set; }
}
