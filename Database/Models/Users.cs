namespace project_heelmeesters.Server.Database.Models
{
    public class Users
    {
        public required int Id { get; set; }

        public required string Email { get; set; }
        public required string PasswordHash { get; set; } = string.Empty;
        public required DateTime BirthDate { get; set; } // Patient verplicht, anderen optioneel
        public string? Gender { get; set; }


        // Rollen: Patient, Specialist, Huisarts, Planner
        public string Role { get; set; } = "patient";


        // Specialist + Huisarts
        public string? BigNumber { get; set; }


        // Specialist
        public string? Specialisme { get; set; }

        // Flags
        public bool EmailVerified { get; set; } = false;
    }
}
