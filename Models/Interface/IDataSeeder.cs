namespace project_heelmeesters.Server.Models.Interface;

using project_heelmeesters.Server.Models.Enums;

public interface IDataSeeder
{
    SeederOrderEnum Order { get; }
    Task SeedAsync();
}