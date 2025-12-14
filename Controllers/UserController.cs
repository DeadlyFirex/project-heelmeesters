using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Extensions;
using project_heelmeesters.Server.Models.Response;

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("user")]
public class UserController : ControllerBase
{
    private readonly SchemaDbContext _context;

    public UserController(
        SchemaDbContext schemaDbContext)
    {
        _context = schemaDbContext;
    }

    // GET /user/all
    /// <summary>
    /// Fetches all users.
    /// </summary>
    /// <returns>
    ///   <list type="bullet">
    ///   <item> HTTP 200 with List[<see cref="UserFetchResponse"/>] </item>
    ///   </list>
    /// </returns>
    [HttpGet]
    [Route("all")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<UserFetchResponse>>> GetUsers()
    {
        return Ok(await _context.User
            .Select(u => new UserFetchResponse
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName =  u.LastName,
                Email = u.Email,
                Gender = (int) u.UserGenderEnum,
                Roles = u.Roles
                    .Select(ur => ur.Id)
                    .ToList()
            }).ToListAsync());
    }
    
    // GET /user/{id}
    /// <summary>
    /// Fetches a single user by Id.
    /// </summary>
    /// <param name="id">
    /// Id of User to Fetch, from route
    /// </param>
    /// <returns>
    ///   <list type="bullet">
    ///   <item> HTTP 200 with List[<see cref="UserFetchResponse"/>] </item>
    ///   </list>
    /// </returns>
    [HttpGet]
    [Route("{id:int}")]
    [Authorize]
    public async Task<ActionResult<UserFetchResponse>> GetUserById([FromRoute] int id)
    {
        var user = await _context.User
            .Where(u => u.Id == id)
            .Select(u => new UserFetchResponse
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                Gender = (int) u.UserGenderEnum,
                Roles = u.Roles
                    .Select(ur => ur.Id)
                    .ToList()
            }).FirstOrDefaultAsync();

        if (user == null)
        {
            return NotFound(new { Message = $"User with ID {id} not found." });
        }

        return Ok(user);
    }
    
    // GET /user/own
    /// <summary>
    /// Fetches the current user record.
    /// </summary>
    /// <returns>
    ///   <list type="bullet">
    ///   <item> HTTP 200 with List[<see cref="UserFetchResponse"/>] </item>
    ///   </list>
    /// </returns>
    [HttpGet]
    [Route("own")]
    [Authorize]
    public async Task<ActionResult<UserFetchResponse>> GetUserOwn()
    {
        var user = await this.GetCurrentUserAsync(_context);
        if (user == null) return Unauthorized();

        return Ok(new UserFetchResponse
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Gender = (int) user.UserGenderEnum,
            Roles = user.Roles
                .Select(ur => ur.Id)
                .ToList()
        });
    }
}