namespace project_heelmeesters.Server.Models.DTO;

public class TreatmentDto
{
    public int Id { get; set; }
    public required string Code { get; set; }
    public required int SpecialismId { get; set; }
    public required string Description { get; set; }
    public required int Duration { get; set; }
    public required decimal Cost { get; set; }
}

