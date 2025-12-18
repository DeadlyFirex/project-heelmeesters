namespace project_heelmeesters.Server.Models.DTO;

public class DeclarationLineDto
{
    public int Id { get; set; }
    public required int TreatmentId { get; set; }
    public required int DeclarationId { get; set; }
    public required string Description { get; set; }
}