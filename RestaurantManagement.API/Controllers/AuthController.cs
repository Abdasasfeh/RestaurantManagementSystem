using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Core.DTOs.Auth;
using RestaurantManagement.Core.Interfaces.Services;

namespace RestaurantManagement.API.Controllers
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
        public async Task<IActionResult> Register(
            RegisterDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _authService.RegisterAsync(
                    dto, cancellationToken);

                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            LoginDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _authService.LoginAsync(
                    dto, cancellationToken);

                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken(
            RefreshTokenRequestDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _authService.RefreshTokenAsync(
                    dto, cancellationToken);

                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }
    }
}
