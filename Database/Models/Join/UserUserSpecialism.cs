namespace project_heelmeesters.Server.Database.Models.Join
{
    public class UserUserSpecialism
    {
        public int UserId { get; set; }
        public Users User { get; set; } = null!;

        public int SpecialismId { get; set; }
        public UsersSpecialisms Specialism { get; set; } = null!;
    }
}