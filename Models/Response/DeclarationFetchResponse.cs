namespace project_heelmeesters.Server.Models.Response;

    public class DeclarationFetchResponse
    {
        public required int Id { get; set; }

        public required int PatientId { get; set; }

        public required int AppointmentId { get; set; }

        public required int SpecialistId { get; set; }
        public required int InsurerId { get; set; }

        public required DateTime CreatedAt { get; set; }
        public required DateTime? SubmittedAt { get; set; }

        public required List<DeclarationLineResponse> Lines { get; set; } = [];
    }