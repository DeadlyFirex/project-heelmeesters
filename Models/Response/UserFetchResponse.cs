namespace project_heelmeesters.Server.Models.Response;

public class UserFetchResponse
{
    public required int Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public required int Gender { get; set; }
    public required List<int> Roles { get; set; }
}