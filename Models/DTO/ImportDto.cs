public class ImportDto
{
    public List<UserSeedDto> Users { get; set; } = new();
    public List<EmployeeSeedDto> Employees { get; set; } = new();
}

public class UserSeedDto
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public int Gender { get; set; }
    public string PasswordHash { get; set; } = "";
    public List<int> Roles { get; set; } = new();
}

public class EmployeeSeedDto
{
    public string BigNumber { get; set; } = "";
    public string UserEmail { get; set; } = ""; // geen UserId
    public List<int> Specializations { get; set; } = new();
    public bool Active { get; set; }
}
