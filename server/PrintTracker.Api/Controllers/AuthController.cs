using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrintTracker.Api.Data;
using PrintTracker.Api.DTOs;
using PrintTracker.Api.Services;

namespace PrintTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly TokenService _tokens;

    public AuthController(AppDbContext db, TokenService tokens)
    {
        _db = db;
        _tokens = tokens;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == req.Email && u.IsActive);
        if (user is null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            return Unauthorized(new { message = "Invalid email or password." });

        var token = _tokens.CreateToken(user);
        return Ok(new AuthResponse(token, ToUserDto(user)));
    }

    private static UserDto ToUserDto(Models.User u) =>
        new(u.Id, u.Email, u.Nickname, u.Role, u.IsActive, u.CreatedAt);
}
