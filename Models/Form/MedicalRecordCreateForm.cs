using System.ComponentModel.DataAnnotations;
using project_heelmeesters.Validators;

namespace project_heelmeesters.Server.Models.Form;

public class MedicalRecordCreateForm
{
    [Required(ErrorMessage = "Er is een patiënt vereist")]
    public required int PatientId { get; set; }
    public string? Diagnoses { get; set; }
    public string? MedicalReports { get; set; }
    
    [MaxLength(1000, ErrorMessage = "Maximaal 1000 tekens.")]
    [MinLength(10, ErrorMessage = "Minimaal 10 tekens.")]
    public string? Description { get; set; }
}