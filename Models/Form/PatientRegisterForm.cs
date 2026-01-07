using System.ComponentModel.DataAnnotations;
using project_heelmeesters.Validators;

namespace project_heelmeesters.Server.Models.Form;

public class PatientRegisterForm
{
    [Required(ErrorMessage = "A first name is required.")]
    [RegularExpression(@"^[A-Za-z\s'-]+$", ErrorMessage = "First name may only contain letters, spaces, apostrophes or hyphens.")]
    public required string FirstName { get; set; }

    [Required(ErrorMessage = "A last name is required.")]
    [RegularExpression(@"^[A-Za-z\s'-]+$", ErrorMessage = "Last name may only contain letters, spaces, apostrophes or hyphens.")]
    public required string LastName { get; set; }

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    public required string Email { get; set; }

    [Required(ErrorMessage = "Gender is required.")]
    public required int Gender { get; set; }

    [Required(ErrorMessage = "Date of Birth is required.")]
    [NotInFuture(ErrorMessage = "Date of birth cannot be in the future.")]
    public required DateTime DateOfBirth { get; set; }

    [Required(ErrorMessage = "Password is required.")]
    [MinLength(8, ErrorMessage = "Password must be at least 8 characters.")]
    [RegularExpression(
        @"^(?=.*[A-Z])(?=.*[!@#$%^&*(),.?""{}|<>]).+$",
        ErrorMessage = "Password must contain at least one uppercase letter and one special character."
    )]
    public required string Password { get; set; }

    [Required(ErrorMessage = "Passwords do not match.")]
    [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
    public required string ConfirmPassword { get; set; }

    [Required(ErrorMessage = "A chosen General Practitioner is required.")]
    public required int GeneralPractitionerId { get; set; }

    [Required(ErrorMessage = "A chosen Insurer is required.")]
    public required int InsurerId { get; set; }
}
