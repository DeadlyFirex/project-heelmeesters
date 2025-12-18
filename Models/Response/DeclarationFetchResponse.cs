namespace project_heelmeesters.Server.Models.Response;

    public class DeclarationFetchResponse
    {
        public required int Id { get; set; }

        public required int PatientId { get; set; }
        public required string PatientFirstName { get; set; }
        public required string PatientLastName { get; set; }
        public required string PatientEmail { get; set; }
        public required int PatientGender { get; set; }
        public required DateTime PatientDateOfBirth { get; set; }

        public required int AppointmentId { get; set; }
        public required DateTime AppointmentStartTime { get; set; }
        public required DateTime AppointmentEndTime { get; set; }
        public required string? AppointmentRemark { get; set; }

        public required int SpecialistId { get; set; }
        public required string SpecialistName { get; set; }

        public required int InsurerId { get; set; }
        public required string InsurerName { get; set; }
        public required string InsurerPhoneNumber { get; set; }
        public required string InsurerEmail { get; set; }

        public required DateTime CreatedAt { get; set; }
        public required DateTime? SubmittedAt { get; set; }

        public required List<DeclarationLineResponse> Lines { get; set; } = [];
    }

    public class DeclarationLineResponse
    {
        public required int Id { get; set; }

        public required int TreatmentId { get; set; }
        public required string TreatmentDescription{ get; set; }
        public required int TreatmentDuration { get; set; }
        public required decimal TreatmentCost { get; set; }
    }