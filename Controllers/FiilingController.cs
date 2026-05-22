using KegTrackingAPI.DTOs;
using KegTrackingAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace KegTrackingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FiilingController : ControllerBase
    {
        private readonly IFiilingService _service;

        public FiilingController(IFiilingService service)
        {
            _service = service;
        }

        [HttpPost("SaveFiiling")]
        public async Task<IActionResult> SaveFiiling([FromBody] FiilingDto dto)
        {
            var result = await _service.SaveFiilingAsync(dto);

            return Ok(new
            {
                success = true,
                message = "Filling successfully",
                data = result
            });
        }
    }
    }
