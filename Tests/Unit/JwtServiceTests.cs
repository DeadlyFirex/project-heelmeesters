using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Collections.Generic;
using Xunit;
using project_heelmeesters.Server.Services;
using project_heelmeesters.Server.Database.Models;
using Microsoft.Extensions.Configuration;

namespace project_heelmeesters.Tests.Services
{
    public class JwtServiceTests
    {
        private readonly JwtService _service;

        public JwtServiceTests()
        {
            // Configuratie voor JWT
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new[]
                {
                    new KeyValuePair<string,string>("Jwt:Key", "ThisIsASecretKeyForTestsOnly123!"),
                    new KeyValuePair<string,string>("Jwt:Issuer", "TestIssuer"),
                    new KeyValuePair<string,string>("Jwt:Audience", "TestAudience")
                }).Build();

            _service = new JwtService(config);
        }

        [Fact]
        public void GenerateToken_ShouldReturnNonNullString()
        {
            // Maak een volledige User aan met alle required members
            var user = new User
            {
                Id = 1,
                FirstName = "John",
                LastName = "Doe",
                Email = "test@test.com",
                Gender = "M",
                DateOfBirth = DateTime.UtcNow.AddYears(-30),
                PasswordHash = "hashedpassword",
                Roles = new List<UserRole>
                {
                    new UserRole
                    {
                        Code = "GPAA",
                        Name = "Employee",
                        Description = "General Practitioner",
                        Employee = true
                    }
                },
                Specializations = new List<UserSpecialism>()
            };

            var token = _service.GenerateToken(user);

            Assert.False(string.IsNullOrEmpty(token));
        }

        [Fact]
        public void GenerateToken_ShouldContainCorrectClaims()
        {
            // Maak een User aan met alle required members
            var user = new User
            {
                Id = 5,
                FirstName = "Alice",
                LastName = "Smith",
                Email = "user@example.com",
                Gender = "F",
                DateOfBirth = DateTime.UtcNow.AddYears(-28),
                PasswordHash = "hashedpassword",
                Roles = new List<UserRole>
                {
                    new UserRole
                    {
                        Code = "Admin",
                        Name = "Administrator",
                        Description = "System administrator role",
                        Employee = true
                    }
                },
                Specializations = new List<UserSpecialism>()
            };

            var token = _service.GenerateToken(user);

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            // Controleer claims
            Assert.Equal(user.Id.ToString(), jwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Sub).Value);
            Assert.Equal(user.Email, jwt.Claims.First(c => c.Type == "email").Value);
            Assert.Equal("Admin", jwt.Claims.First(c => c.Type == "roles").Value); // let op: "roles" plural
            Assert.True(jwt.ValidTo > DateTime.UtcNow);
        }
    }
}
