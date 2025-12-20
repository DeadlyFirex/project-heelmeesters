namespace project_heelmeesters.Server.Models.Response
{
    public class DeclarationLineResponse
    {
        public required int Id { get; set; }

        public required int TreatmentId { get; set; }
        public required string TreatmentDescription { get; set; }
        public required int TreatmentDuration { get; set; }
        public required decimal TreatmentCost { get; set; }
    }
}
