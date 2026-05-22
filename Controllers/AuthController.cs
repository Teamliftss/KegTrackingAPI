using KegTrackingAPI.Common;
using KegTrackingAPI.DTOs;
using KegTrackingAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KegTrackingAPI.Controllers
{
    [ApiController]
    [Route("api/auth")]
    [Produces("application/json")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;

        public AuthController(IAuthService service)
        {
            _service = service;
        }

        // ✅ HttpContext.RequestAborted is the CancellationToken that fires when:
        //    - Client disconnects / closes the browser tab
        //    - Client timeout fires
        //    - Server is shutting down gracefully
        // Passing it down ensures DB calls cancel cleanly in all these cases.

        [HttpPost("register")]
        [ProducesResponseType(typeof(ApiResponse), 200)]
        [ProducesResponseType(typeof(ApiResponse), 400)]
        [ProducesResponseType(typeof(ApiResponse), 409)]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            await _service.RegisterAsync(dto, HttpContext.RequestAborted);
            return Ok(ApiResponse.Ok("Account created successfully."));
        }

        [HttpPost("login")]
        [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 400)]
        [ProducesResponseType(typeof(ApiResponse), 401)]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var result = await _service.LoginAsync(dto, HttpContext.RequestAborted);
            return Ok(ApiResponse<AuthResponseDto>.Ok(result, "Login successful."));
        }

        [HttpPost("refresh")]
        [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 401)]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenDto dto)
        {
            var result = await _service.RefreshTokenAsync(dto.RefreshToken, HttpContext.RequestAborted);
            return Ok(ApiResponse<AuthResponseDto>.Ok(result, "Token refreshed."));
        }

        [HttpPost("logout")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse), 200)]
        public async Task<IActionResult> Logout([FromBody] RefreshTokenDto dto)
        {
            await _service.RevokeRefreshTokenAsync(dto.RefreshToken, HttpContext.RequestAborted);
            return Ok(ApiResponse.Ok("Logged out successfully."));
        }
    }
}
