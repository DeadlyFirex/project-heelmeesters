using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.DTO;

namespace project_heelmeesters.Server.Controllers
{
    [ApiController]
    [Route("users")]
    public class UserController : ControllerBase
    {
        private readonly UsersDbContext _context;

        public UserController(UsersDbContext context)
        {
            _context = context;
        }

        // GET /users
        [HttpGet]
        [Route("all")]
        public async Task<ActionResult<IEnumerable<UserSafeDto>>> GetUsers()
        {
            var users = await _context.User
                .Select(u => new UserSafeDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email,
                    Gender = u.Gender,
                    DateOfBirth = u.DateOfBirth,
                    Roles = u.Roles.Select(r => r.Code).ToList(),
                    Specializations = u.Specializations.Select(s => s.Code).ToList(),
                    BigNumber = u.BigNumber
                })
                .ToListAsync();

            return Ok(users);
        }
    }
}
