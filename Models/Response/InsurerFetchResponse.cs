namespace project_heelmeesters.Server.Models.Response;

public class InsurerFetchResponse
{
    public required int Id { get; set; }
    public required string Name { get; set; }
    public required string PhoneNumber { get; set; }
    public required string Email { get; set; }
}
