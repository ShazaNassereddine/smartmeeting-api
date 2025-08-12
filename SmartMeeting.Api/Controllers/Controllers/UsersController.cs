using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartMeeting.Api.Data;
using SmartMeeting.Api.Models;

namespace SmartMeeting.Api.Controllers;

[ApiController]
[Route("api/[controller]")] 
public class UsersController : ControllerBase
{
    private readonly AppDbContext _context;
    public UsersController(AppDbContext context) => _context = context;

    public record CreateUserDto(string Name, string Email, string Password, string? Role);
    public record UpdateUserDto(string? Name, string? Password, string? Role);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var exists = await _context.User.AnyAsync(u => u.Email == dto.Email);
        if (exists) return Conflict(new { message = "email already exists" });

        var user = new User
        {
            Name = dto.Name,
            Email = dto.Email,
            PasswordHash = dto.Password, 
            Role = string.IsNullOrWhiteSpace(dto.Role) ? "employee" : dto.Role!
        };

        _context.User.Add(user);   
        await _context.SaveChangesAsync();

        var result = new { user.UserId, user.Name, user.Email, user.Role };
        return CreatedAtAction(nameof(GetById), new { id = user.UserId }, result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await _context.User
            .AsNoTracking()
            .Select(u => new { u.UserId, u.Name, u.Email, u.Role })
            .ToListAsync();

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _context.User.AsNoTracking()
            .Where(u => u.UserId == id)
            .Select(u => new { u.UserId, u.Name, u.Email, u.Role })
            .FirstOrDefaultAsync();

        return user is null ? NotFound() : Ok(user);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateUserDto dto)
    {
        var user = await _context.User.FirstOrDefaultAsync(u => u.UserId == id);
        if (user is null) return NotFound();

        if (!string.IsNullOrWhiteSpace(dto.Name)) user.Name = dto.Name!;
        if (!string.IsNullOrWhiteSpace(dto.Role)) user.Role = dto.Role!;
        if (!string.IsNullOrWhiteSpace(dto.Password)) user.PasswordHash = dto.Password!;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _context.User.FirstOrDefaultAsync(u => u.UserId == id);
        if (user is null) return NotFound();

        _context.User.Remove(user);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
