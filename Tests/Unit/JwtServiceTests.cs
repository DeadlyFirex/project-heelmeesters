using Microsoft.Extensions.Configuration;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Services;
using System.Data;
using System.IdentityModel.Tokens.Jwt;

public class JwtServiceTests
{
    [Fact]
    public void GenerateToken_ShouldContainClaims()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string>
            {
                { "Jwt:Key", "this_is_a_very_long_test_key_123456789" },
                { "Jwt:Issuer", "TestIssuer" },
                { "Jwt:Audience", "TestAudience" }
            })
            .Build();


        var service = new JwtService(config);
        var user = new User
        {
            Id = 1,
            Email = "test@example.com",
            FirstName = "Test",
            LastName = "User",
            Gender = "M",
            DateOfBirth = new DateTime(1990, 1, 1),
            PasswordHash = "hashedpassword",
            Roles = new List<UserRole>
            {
                new UserRole
                {
                    Name = "Administrator",
                    Description = "Admin role",
                    Code = "ADMIN",
                    Employee = false
                }
            }
        };

        string token = service.GenerateToken(user);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        Assert.Equal("1", jwt.Subject);
        Assert.Contains(jwt.Claims, c => c.Type == "email" && c.Value == "test@example.com");
        Assert.Contains(jwt.Claims, c => c.Type == "roles" && c.Value.Contains("ADMIN"));
    }
}
