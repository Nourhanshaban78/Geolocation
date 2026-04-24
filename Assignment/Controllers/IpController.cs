using Assignment.Responses;
using Assignment.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Assignment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IpController : ControllerBase
    {
        private readonly IIpService _ipService;

        public IpController(IIpService ipService)
        {
            _ipService = ipService;
        }

        
        [HttpGet("lookup")]
        [ProducesResponseType(typeof(ApiResponse<GeoLocationResponse>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 400)]
        [ProducesResponseType(typeof(ApiResponse<object>), 404)]
        public async Task<IActionResult> Lookup([FromQuery] string? ipAddress = null)
        {
            var ip = ipAddress ?? GetCallerIp();

            if (string.IsNullOrWhiteSpace(ip))
                return BadRequest(ApiResponse<object>.Fail("Could not determine IP address."));

            if (!IpService.IsValidIp(ip))
                return BadRequest(ApiResponse<object>.Fail($"'{ip}' is not a valid IP address."));

            var result = await _ipService.LookupAsync(ip);

            if (result is null)
                return NotFound(ApiResponse<object>.Fail($"Could not fetch geolocation data for IP '{ip}'."));

            return Ok(ApiResponse<GeoLocationResponse>.Ok(result));
        }

       
        [HttpGet("check-block")]
        [ProducesResponseType(typeof(ApiResponse<IpBlockCheckResponse>), 200)]
        public async Task<IActionResult> CheckBlock()
        {
            var ip = GetCallerIp() ?? "unknown";
            var userAgent = Request.Headers.UserAgent.ToString();

            var result = await _ipService.CheckBlockAsync(ip, userAgent);

            var statusCode = result.IsBlocked ? StatusCodes.Status403Forbidden : StatusCodes.Status200OK;
            return StatusCode(statusCode, ApiResponse<IpBlockCheckResponse>.Ok(result));
        }

    

        private string? GetCallerIp()
        {
            var forwarded = Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrEmpty(forwarded))
                return forwarded.Split(',')[0].Trim();

            return HttpContext.Connection.RemoteIpAddress?.ToString();
        }
    }
}
