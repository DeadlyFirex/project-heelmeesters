using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Configuration;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Services;

namespace project_heelmeesters.Tests.Unit;

public class JwtServiceTests
{
    private readonly JwtService _service;

    public JwtServiceTests()
    {
        // Configuratie voor JWT
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new[]
            {
                new KeyValuePair<string, string>("Jwt:Key", "ThisIsASecretKeyForTestsOnly123!"),
                new KeyValuePair<string, string>("Jwt:Issuer", "TestIssuer"),
                new KeyValuePair<string, string>("Jwt:Audience", "TestAudience")
            }!).Build();

        _service = new JwtService(config);
    }

    [Fact]
    public void GenerateToken_ShouldReturnNonNullString()
    {
        var user = new User
        {
            FirstName = "Alice",
            LastName = "Smith",
            Email = "user@example.com",
            Gender = "F",
            PasswordHash = "hashedpassword",
        };
        
        var employee = new Employee
        {
            Id = 1,
            UserId = user.Id,
            BigNumber =  "1234567890",
            Roles = new List<EmployeeRole>
            {
                new()
                {
                    Code = "GPAA",
                    Name = "Employee",
                    Description = "General Practitioner",
                }
            },
            Specializations = new List<EmployeeSpecialism>()
        };

        var token = _service.GenerateToken(user);

        Assert.False(string.IsNullOrEmpty(token));
    }

    [Fact]
    public void GenerateToken_ShouldContainCorrectClaims()
    {
        var user = new User
        {
            FirstName = "Alice",
            LastName = "Smith",
            Email = "user@example.com",
            Gender = "F",
            PasswordHash = "hashedpassword",
        };
        
        var employee = new Employee
        {
            Id = 5,
            UserId = user.Id,
            BigNumber =  "1234567890",
            Roles = new List<EmployeeRole>
            {
                new()
                {
                    Code = "Admin",
                    Name = "Administrator",
                    Description = "System administrator role",
                }
            },
            Specializations = new List<EmployeeSpecialism>()
        };

        var token = _service.GenerateToken(user);

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(token);

        // Controleer claims
        Assert.Equal(employee.Id.ToString(), jwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Sub).Value);
        Assert.Equal(employee.User!.Email, jwt.Claims.First(c => c.Type == "email").Value);
        Assert.Equal("Admin", jwt.Claims.First(c => c.Type == "roles").Value); // let op: "roles" plural
        Assert.True(jwt.ValidTo > DateTime.UtcNow);
    }
}