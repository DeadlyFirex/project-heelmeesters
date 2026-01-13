namespace project_heelmeesters.Server.Models.Interface;

public interface IDataSeeder
{
    int Order { get; }
    Task SeedAsync();
}