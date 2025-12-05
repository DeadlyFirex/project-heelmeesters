namespace project_heelmeesters.Server.Models.DTO.Declaration;

public class DeclarationLineDto
{
    public int Id { get; set; }

    // Link to the parent declaration
    public required int DeclarationId { get; set; }

    public required string TreatmentCode { get; set; }
    public required string Description { get; set; }

    public required decimal TreatmentCost { get; set; }
}