using Microsoft.AspNetCore.Mvc;
using ParkingSystem.Api.Services;
using System.Security.Claims;

namespace ParkingSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthenticationService _authService;

        public AuthController(IAuthenticationService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            // Simple authentication - in a real app, this would check against a database
            if (IsValidUser(request.Username, request.Password))
            {
                var role = GetUserRole(request.Username);
                var token = _authService.GenerateToken(request.Username, role);
                
                return Ok(new
                {
                    token = token,
                    username = request.Username,
                    role = role,
                    expiresAt = DateTime.UtcNow.AddHours(8)
                });
            }

            return Unauthorized(new { message = "Invalid credentials" });
        }

        [HttpPost("login/security")]
        public IActionResult LoginSecurity([FromBody] LoginRequest request)
        {
            // Security personnel login - simplified for demo
            if (request.Username == "security" && request.Password == "security123")
            {
                var token = _authService.GenerateToken(request.Username, "Security");
                
                return Ok(new
                {
                    token = token,
                    username = request.Username,
                    role = "Security",
                    expiresAt = DateTime.UtcNow.AddHours(8)
                });
            }

            return Unauthorized(new { message = "Invalid security credentials" });
        }

        private bool IsValidUser(string username, string password)
        {
            // Simplified user validation - in a real app, this would check against a database
            return (username == "admin" && password == "admin123") ||
                   (username == "security" && password == "security123");
        }

        private string GetUserRole(string username)
        {
            return username switch
            {
                "admin" => "Admin",
                "security" => "Security",
                _ => "User"
            };
        }
    }

    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
