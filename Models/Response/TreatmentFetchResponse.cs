using project_heelmeesters.Server.Database.Models;
using System.ComponentModel.DataAnnotations;

namespace project_heelmeesters.Server.Models.Response;

public class TreatmentFetchResponse
{
    public required int Id { get; set; }
    public required string Description { get; set; }
    public required int SpecialismId { get; set; }
    public required int Duration { get; set; }
    public required decimal Cost { get; set; }
}