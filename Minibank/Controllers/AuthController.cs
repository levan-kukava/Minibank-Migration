using Microsoft.AspNetCore.Mvc;
using MiniBank.DTOs;
using MiniBank.Helpers;
using MiniBank.Services;

namespace MiniBank.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly JwtHelper _jwtHelper;

    public AuthController(IUserService userService, JwtHelper jwtHelper)
    {
        _userService = userService;
        _jwtHelper = jwtHelper;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        if (await _userService.GetByUsername(dto.Username) != null)
            return BadRequest(new { error = "User already exists" });

        var user = await _userService.Create(dto);

        // Never return the whole User object: it contains the password hash and ID number
        return Ok(new { user.Id, user.Username });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var user = await _userService.GetByUsername(dto.Username);
        if (user == null || !_userService.VerifyPassword(user, dto.Password))
            return Unauthorized(new { error = "Invalid username or password" });

        var token = _jwtHelper.GenerateToken(user.Id, user.Username);
        return Ok(new { user.Id, user.Username, token });
    }
}
