using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Database.Models;

public class EmployeeSpecialism
{
    [Key]
    public int Id { get; set; }
    
    [Required, MaxLength(100)]
    public required string Name { get; set; }
    
    [Required, MaxLength(250)]
    public required string Description { get; set; }

    [Required, MaxLength(4)]
    public required string Code { get; set; }
    
    public ICollection<Employee> Employees { get; set; } = new HashSet<Employee>();
    public ICollection<Treatment> Treatments { get; set; } = new HashSet<Treatment>();
}
