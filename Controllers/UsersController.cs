using Microsoft.AspNetCore.Mvc;
using PlantTracker.DTOs;
using PlantTracker.Extensions;
using PlantTracker.Model;
using PlantTracker.Services;

namespace PlantTracker.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IService<User> _userService;

    public UsersController(IService<User> userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<User>>> GetUsers()
    {
        var users = await _userService.GetAllAsync();

        var safeUsers = users.Select(user => user.MakeSafe()).ToList();

        return Ok(safeUsers);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<User>> GetUserById(int id)
    {
        var user = await _userService.GetByIdAsync(id);

        return user is null ? NotFound() : Ok(user.MakeSafe());
    }

    [HttpPost("create")]
    public async Task<ActionResult<User>> CreateUser([FromBody] User user)
    {
        await _userService.AddAsync(user);
        await _userService.SaveChangesAsync();

        return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, user.MakeSafe());
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<User>> UpdateUser([FromBody] UpdateUserDto updatedUser, int id)
    {
        var user = await _userService.GetByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        _userService.Update(user, updatedUser);
        await _userService.SaveChangesAsync();

        return Ok(user);
    }
}
