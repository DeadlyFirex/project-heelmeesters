using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Models.DTO.Insurer
{
    public class InsurerDto
    {
        public int Id { get; set; }

        public required string Name { get; set; }

        public required string PhoneNumber { get; set; }

        public required string Email { get; set; }

        public required List<string> Users { get; set; }
    }
}
