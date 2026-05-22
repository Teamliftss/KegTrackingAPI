using KegTrackingAPI.Common;
using KegTrackingAPI.DTOs;
using KegTrackingAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KegTrackingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KegRegistrationController : ControllerBase
    {
        private readonly IKegRegistrationService _service; 
        public KegRegistrationController(IKegRegistrationService service)
        {
            _service = service; 
        }
    
    [HttpPost("register")]
        [ProducesResponseType(typeof(ApiResponse), 200)]
        [ProducesResponseType(typeof(ApiResponse), 400)] 
        public async Task<IActionResult> Register([FromBody]RegistrationDto dto) 
        {
            await _service.RegisterKegAsync(dto, HttpContext.RequestAborted);
            return Ok(ApiResponse.Ok("Keg registered successfully.")); }
    }
}
