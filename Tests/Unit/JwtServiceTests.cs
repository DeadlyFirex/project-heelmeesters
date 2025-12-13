using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Configuration;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Services;

namespace project_heelmeesters.Tests.Unit;

public class JwtServiceTests
{
    // TODO: Fix this.
    // private readonly JwtService _service;
    //
    // public JwtServiceTests()
    // {
    //     // Configuratie voor JWT
    //     var config = new ConfigurationBuilder()
    //         .AddInMemoryCollection(new[]
    //         {
    //             new KeyValuePair<string, string>("Jwt:Key", "ThisIsASecretKeyForTestsOnly123!"),
    //             new KeyValuePair<string, string>("Jwt:Issuer", "TestIssuer"),
    //             new KeyValuePair<string, string>("Jwt:Audience", "TestAudience")
    //         }!).Build();
    //
    //     _service = new JwtService(config);
    // }
    //
    // [Fact]
    // public void GenerateToken_ShouldReturnNonNullString()
    // {
    //     var user = new User
    //     {
    //         FirstName = "Alice",
    //         LastName = "Smith",
    //         Email = "user@example.com",
    //         Gender = "F",
    //         PasswordHash = "hashedpassword",
    //     };
    //
    //     var token = _service.GenerateToken(user);
    //
    //     Assert.False(string.IsNullOrEmpty(token));
    // }
    //
    // [Fact]
    // public void GenerateToken_ShouldContainCorrectClaims()
    // {
    //     var user = new User
    //     {
    //         FirstName = "Alice",
    //         LastName = "Smith",
    //         Email = "user@example.com",
    //         Gender = "F",
    //         PasswordHash = "hashedpassword",
    //     };
    //
    //     var token = _service.GenerateToken(user);
    //
    //     var handler = new JwtSecurityTokenHandler();
    //     var jwt = handler.ReadJwtToken(token);
    //
    //     Assert.Equal(user.Email, jwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Sub).Value);
    //
    //
    //     Assert.True(jwt.ValidTo > DateTime.UtcNow);
    // }
}
