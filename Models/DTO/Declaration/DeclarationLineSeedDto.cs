namespace project_heelmeesters.Server.Models.DTO.Declaration;

public class DeclarationLineSeedDto
{
    public int Id { get; set; }

    // Link to the parent declaration
    public int DeclarationId { get; set; }

    public required string TreatmentCode { get; set; }
    public required string Description { get; set; }

    public decimal TreatmentAmount { get; set; }
}