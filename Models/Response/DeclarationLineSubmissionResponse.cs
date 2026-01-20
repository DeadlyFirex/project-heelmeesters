namespace project_heelmeesters.Server.Models.Response;

    public class DeclarationLineSubmissionResponse 
    {
        public required string PolicyNumber { get; set; }
        public required string TreatmentCode { get; set; }
        public required decimal Cost { get; set; }
    }
