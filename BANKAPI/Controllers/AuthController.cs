using BANKAPI.Model;
using BANKAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BANKAPI.Controllers
{
    [ApiController]
    [Route("auth")]
    public class AuthController : ControllerBase
    {
        private readonly JwtService JwtService;

        public AuthController(JwtService jwtService)
        {
            JwtService = jwtService;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public IActionResult Login([FromBody] LoginRequest req)
        {
            if (req.Username != "admin" || req.Password != "admin123")
                return Unauthorized();

            var accessToken = JwtService.GenerateToken(req.Username);
            return Ok(new LoginResponse(accessToken));
        }

        [HttpGet("me")]
        [Authorize]
        public IActionResult Me()
        {
            var username = User.Identity?.Name;
            return Ok(new { username });
        }
    }
}
