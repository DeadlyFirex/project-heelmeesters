using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Extensions;

public static class ControllerExtensions
{
    public static async Task<User?> GetCurrentUserAsync(this ControllerBase controller, SchemaDbContext context)
    {
        var idClaim = controller.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(idClaim))
            return null;
        
        return await context.User
            .Include(u => u.Roles)
            .Include(u => u.Patient)
            .Include(u => u.Employee)
            .FirstOrDefaultAsync(u => u.Id.ToString() == idClaim);
    }
}

/* Example usage inside a controller endpoint:

// csharp
[ApiController]
[Route("api/[controller]")]
public class AccountController : ControllerBase
{
    private readonly SchemaDbContext _context;

    public AccountController(SchemaDbContext context)
    {
        _context = context;
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetMe()
    {
        var user = await this.GetCurrentUserAsync(_context);
        if (user == null) return Unauthorized();

        return Ok(new
        {
            user.Id,
            user.Email,
            Roles = user.Roles.Select(r => r.Name)
        });
    }
}
*/