namespace project_heelmeesters.Server.Models.Response;

public class EmployeeFetchResponse
{
    public required int Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public required int Gender { get; set; }
    public required string BigNumber { get; set; }
    public required int UserId { get; set; }
            public List<string> Roles { get; set; } = new();
            public List<string> Specializations { get; set; } = new();
            public List<int> TreatmentIds { get; set; } = new();
            public required Boolean Active { get; set; }
        }