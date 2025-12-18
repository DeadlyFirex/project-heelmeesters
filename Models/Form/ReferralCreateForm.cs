using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Models.Form;

public class ReferralCreateForm
{
    [Required(ErrorMessage = "Selecteer een patiënt.")]
    public required int PatientId { get; set; }

    [Required(ErrorMessage = "Reden is verplicht.")]
    [MaxLength(250, ErrorMessage = "Maximaal 250 tekens.")]
    [MinLength(2, ErrorMessage = "Minimaal 2 tekens.")]
    public required string Description { get; set; }
    [Required(ErrorMessage = "Selecteer een behandeling.")]
    public required int TreatmentId { get; set; }
}