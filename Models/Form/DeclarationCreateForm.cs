using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Models.Form;

public class DeclarationCreateForm
{
    [Required(ErrorMessage = "Patiënt ID is verplicht.")]
    public required int PatientId { get; set; }

    [Required(ErrorMessage = "Afspraak ID is verplicht.")]
    public required int AppointmentId { get; set; }

    [Required(ErrorMessage = "Specialist ID is verplicht.")]
    public required int SpecialistId { get; set; }

    [Required(ErrorMessage = "Verzekeraar ID is verplicht.")]
    public required int InsurerId { get; set; }

    public List<DeclarationLineCreateForm>? Lines { get; set; }
}

public class DeclarationLineCreateForm
{
    [Required(ErrorMessage = "Behandeling ID is verplicht.")]
    public required int TreatmentId { get; set; }

    [Required(ErrorMessage = "Beschrijving is verplicht.")]
    [MaxLength(1000)]
    public required string Description { get; set; }
}

