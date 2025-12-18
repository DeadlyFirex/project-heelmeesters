namespace project_heelmeesters.Server.Models.Response;

public class EmployeeSimpleFetchResponse
{
    public required int Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
}