
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.DTOs;
using UserManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace UserManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    // GET: api/users
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] byte? roleId = null,
        [FromQuery] bool? isActive = null)
    {
        var users = await _userService.GetPagedAsync(
            page,
            pageSize,
            search,
            roleId,
            isActive
        );

        return Ok(users);
    }

    // GET: api/users/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _userService.GetByIdAsync(id);

        if (user == null)
        {
            return NotFound(new
            {
                message = "Usuario no encontrado."
            });
        }

        return Ok(user);
    }

    // POST: api/users
   [Authorize(Roles = "1,2")]
[HttpPost]
public async Task<IActionResult> Create(
    [FromBody] CreateUserDto dto)
{
    try
    {
        var user = await _userService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = user.UserId },
            user
        );
    }
    catch (UnauthorizedAccessException)
    {
        return Forbid();
    }
    catch (InvalidOperationException ex)
    {
        return BadRequest(new
        {
            message = ex.Message
        });
    }
}

    // PUT: api/users/5
   [Authorize(Roles = "1,2")]
[HttpPut("{id:int}")]
public async Task<IActionResult> Update(
    int id,
    [FromBody] UpdateUserDto dto)
{
    try
    {
        var user = await _userService.UpdateAsync(id, dto);

        if (user == null)
            return NotFound(new { message = "Usuario no encontrado." });

        return Ok(user);
    }
    catch (UnauthorizedAccessException)
    {
        return Forbid();
    }
    catch (InvalidOperationException ex)
    {
        return BadRequest(new { message = ex.Message });
    }
}

    // PATCH: api/users/5/deactivate
    [Authorize(Roles = "1,2")]
[HttpPatch("{id:int}/deactivate")]
public async Task<IActionResult> Deactivate(int id)
{
    try
    {
        bool result = await _userService.DeactivateAsync(id);

        if (!result)
            return NotFound(new { message = "Usuario no encontrado." });

        return NoContent();
    }
    catch (UnauthorizedAccessException)
    {
        return Forbid();
    }
    catch (InvalidOperationException ex)
    {
        return BadRequest(new { message = ex.Message });
    }
}

    // DELETE: api/users/5
   [Authorize(Roles = "1,2")]
[HttpDelete("{id:int}")]
public async Task<IActionResult> Delete(int id)
{
    try
    {
        bool result = await _userService.DeleteAsync(id);

        if (!result)
            return NotFound(new { message = "Usuario no encontrado." });

        return NoContent();
    }
    catch (UnauthorizedAccessException)
    {
        return Forbid();
    }
    catch (InvalidOperationException ex)
    {
        return BadRequest(new { message = ex.Message });
    }
}
}
