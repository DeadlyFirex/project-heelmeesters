using project_heelmeesters.Server.Models.DTO;

namespace project_heelmeesters.Server.Models.Interface;

public interface IUserImportService
{
    Task ImportAsync(IEnumerable<UserSeedDto> users);
}