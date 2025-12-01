using System.ComponentModel.DataAnnotations.Schema;

namespace project_heelmeesters.Server.Database.Models.Join
{
    public class UserUserRole
    {
        public int UserId { get; set; }
        public Users User { get; set; } = null!;

        public int RoleId { get; set; }
        public UserRoles Role { get; set; } = null!;
    }
}