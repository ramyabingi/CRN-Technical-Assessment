using Microsoft.AspNetCore.Mvc;
using ProductManagementAPI.Application.DTOs;
using ProductManagementAPI.Infrastructure.Identity;

namespace ProductManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly JwtService _jwtService;

    public AuthController(JwtService jwtService)
    {
        _jwtService = jwtService;
    }

    //[HttpPost("login")]
    //public IActionResult Login(string username, string password)
    //{
    //    // Demo login
    //    if (username == "admin" && password == "admin123")
    //    {
    //        var token = _jwtService.GenerateToken(username);

    //        return Ok(new { Token = token });
    //    }

    //    return Unauthorized();
    //}

    [HttpPost("login")]
    public IActionResult Login(LoginRequestDto request)
    {
        string role = "";

        if (request.Username == "admin" &&
            request.Password == "admin123")
        {
            role = "Admin";
        }
        else if (request.Username == "user" &&
                 request.Password == "user123")
        {
            role = "User";
        }
        else
        {
            return Unauthorized();
        }

        var accessToken =
            _jwtService.GenerateToken(
                request.Username,
                role);

        var refreshToken =
            _jwtService.GenerateRefreshToken();

        return Ok(new AuthResponseDto
        {
            AccessToken = accessToken,

            RefreshToken = refreshToken
        });
    }
    [HttpPost("refresh")]
    public IActionResult Refresh(string refreshToken)
    {
        if (string.IsNullOrEmpty(refreshToken))
        {
            return BadRequest("Refresh token is required");
        }

        var newAccessToken =
            _jwtService.GenerateToken(
                "admin",
                "Admin");

        return Ok(new
        {
            AccessToken = newAccessToken
        });
    }
}