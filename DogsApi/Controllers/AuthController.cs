using Microsoft.AspNetCore.Mvc;
using DogsApi.Services;

namespace DogsApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly JwtService _jwtService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(JwtService jwtService, ILogger<AuthController> logger)
    {
        _jwtService = jwtService;
        _logger = logger;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        // Simple validation - in production use proper user authentication
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest("Username and password are required");
        }

        // Demo: accept any username with password "demo123"
        if (request.Password != "demo123")
        {
            _logger.LogWarning("Failed login attempt for user: {Username}", request.Username);
            return Unauthorized("Invalid credentials");
        }

        var token = _jwtService.GenerateToken(request.Username);
        _logger.LogInformation("User {Username} logged in successfully", request.Username);
        
        return Ok(new { token });
    }
}

public record LoginRequest(string Username, string Password);
