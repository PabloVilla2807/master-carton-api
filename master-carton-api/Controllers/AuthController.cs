using master_carton_api.Application.DTOs.Auth;
using master_carton_api.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace master_carton_api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto dto)
        {
            var result = await _authService.LoginAsync(dto);

            if (result is null)
                return Unauthorized("Invalid credentials");

            return Ok(result);
        }
    }

}
