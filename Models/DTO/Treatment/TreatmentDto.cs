namespace project_heelmeesters.Server.Models.DTO.Treatment
{
    public class TreatmentDto
    {
        public int Id { get; set; }
        public required string TreatmentCode { get; set; }
        public required int SpecialismId { get; set; }
        public required string Description { get; set; }
        public required int Duration { get; set; }
        public required decimal Price { get; set; }
    }
}
