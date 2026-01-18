using project_heelmeesters.Server.Models.DTO;

namespace project_heelmeesters.Server.Models.Interface;

public interface IEmployeeImportService
{
    Task ImportAsync(IEnumerable<EmployeeSeedDto> users);
}