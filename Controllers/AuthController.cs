using AuraPerfume.Services;
using AuraPerfume.Services.AuthService;
using AuraPerfume.Services.AuthService.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace AuraPerfume.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _authService.RegisterAsync(model);
            if (result == null)
                return BadRequest("Registration failed. User may already exist or password criteria were not met.");

            return Ok(result);
        }
        
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _authService.LoginAsync(model);
            if (result == null)
                return Unauthorized("Invalid email or password.");

            return Ok(result);
        }
    }
}