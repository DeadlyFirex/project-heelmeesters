using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Models.Response
{
    public class MedicalRecordFetchResponse
    {
        public int Id { get; set; }
        public required int PatientId { get; set; }
        public required int EmployeeId { get; set; }
        public required DateTime CreatedAt { get; set; } 
        public string? Diagnoses { get; set; }
        public string? MedicalReports { get; set; }
        public string? Description { get; set; }
    }
}