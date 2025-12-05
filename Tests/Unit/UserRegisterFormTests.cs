using System.ComponentModel.DataAnnotations;
using project_heelmeesters.Server.Models.Form.User;

public class UserRegisterFormTests
{
    [Fact]
    public void ValidModel_ShouldBeValid()
    {
        var model = new UserRegisterForm
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "john@doe.com",
            Gender = "Male",
            DateOfBirth = DateTime.Now.AddYears(-25),
            Password = "Test123!"
        };

        var context = new ValidationContext(model);
        var results = new List<ValidationResult>();
        var valid = Validator.TryValidateObject(model, context, results, true);

        Assert.True(valid);
    }

    [Fact]
    public void MissingEmail_ShouldBeInvalid()
    {
        var model = new UserRegisterForm
        {
            FirstName = "John",
            LastName = "Doe",
            Email = null!,
            Gender = "Male",
            DateOfBirth = DateTime.Now.AddYears(-25),
            Password = "Test123!"
        };

        var context = new ValidationContext(model);
        var results = new List<ValidationResult>();
        var valid = Validator.TryValidateObject(model, context, results, true);

        Assert.False(valid);
        Assert.Contains(results, r => r.ErrorMessage == "Email is required.");
    }
}
