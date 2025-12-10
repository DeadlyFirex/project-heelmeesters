using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Models.Response;

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("user")]
public class UserController : ControllerBase
{
    private readonly UsersDbContext _usersDbContext;

    public UserController(
        UsersDbContext usersDbContext)
    {
        _usersDbContext = usersDbContext;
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
        return Ok(await _usersDbContext.User
            .Select(u => new UserFetchResponse
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName =  u.LastName,
                Email = u.Email,
                Gender = u.Gender,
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
    [Route("{id}")]
    [Authorize]
    public async Task<ActionResult<UserFetchResponse>> GetUserById([FromRoute] int id)
    {
        var user = await _usersDbContext.User
            .Where(u => u.Id == id)
            .Select(u => new UserFetchResponse
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                Gender = u.Gender,
            }).FirstOrDefaultAsync();

        if (user == null)
        {
            return NotFound(new { Message = $"User with ID {id} not found." });
        }

        return Ok(user);
    }
}