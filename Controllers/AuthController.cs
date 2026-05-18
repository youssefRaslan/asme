using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using asme.Application.DTOs;
using asme.Application.Interfaces;

namespace asme.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginDto)
        {
            var token = await _authService.AuthenticateAsync(loginDto);

            if (token == null)
            {
                return Unauthorized(new { message = "Invalid email, password, or role." });
            }

            return Ok(token);
        }
    }
}