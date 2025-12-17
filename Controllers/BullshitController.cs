using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.Enums;
using project_heelmeesters.Server.Models.Form;
using project_heelmeesters.Server.Models.Interface;
using project_heelmeesters.Server.Models.Response;
using project_heelmeesters.Server.Services;

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("bullshit")]
public class BullshitController : ControllerBase
{

    private readonly PasswordService _passwordService;

    public BullshitController(
        PasswordService passwordService)
    {
        _passwordService = passwordService;
    }

    [HttpGet]
    [Route("{plaintext}")]
    public async Task<ActionResult<string>> Register([FromRoute] string plaintext)
    {

        return Ok(new List<string>
        {
            plaintext,
            _passwordService.Hash(plaintext)
        });
    }
}