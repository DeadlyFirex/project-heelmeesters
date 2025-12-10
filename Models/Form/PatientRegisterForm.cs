using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Models.Form;

public class PatientRegisterForm
{
    [Required(ErrorMessage = "A first name is required.")]
    public required string FirstName { get; set; }
    [Required(ErrorMessage = "A last name is required.")]
    public required string LastName { get; set; }
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    public required string Email { get; set; }
    [Required(ErrorMessage = "Gender is required")]
    public required string Gender { get; set; }
    [Required(ErrorMessage = "Date of Birth is required")]
    public required DateTime DateOfBirth { get; set; }
    [Required(ErrorMessage = "Password is required.")]
    public required string Password { get; set; }
    
    [Required(ErrorMessage = "A chosen GeneralPractitioner is required.")]
    public required int GeneralPractitionerId { get; set; }
    [Required(ErrorMessage = "A chosen Insurer is required.")]
    public required int InsurerId { get; set; }
}

