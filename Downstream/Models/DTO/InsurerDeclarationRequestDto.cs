namespace project_heelmeesters.Downstream.Models.DTO;

public class InsurerDeclarationRequestDto
{
    public string PolicyNumber { get; set; } = default!;
    public string TreatmentCode { get; set; } = default!;
    public decimal Cost { get; set; }
}