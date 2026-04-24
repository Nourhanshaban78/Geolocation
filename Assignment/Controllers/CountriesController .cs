using Assignment.DTOs;
using Assignment.Responses;
using Assignment.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Assignment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountriesController : ControllerBase
    {
        private readonly ICountryService _countryService;

        public CountriesController(ICountryService countryService)
        {
            _countryService = countryService;
        }

        [HttpPost("block")]
        [ProducesResponseType(typeof(ApiResponse<BlockedCountryResponse>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 409)]
        [ProducesResponseType(typeof(ApiResponse<object>), 400)]
        public async Task<IActionResult> BlockCountry([FromBody] BlockCountryRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<object>.Fail("Invalid request."));

            var (success, message, data) = await _countryService.BlockCountryAsync(request.CountryCode);

            if (!success)
                return Conflict(ApiResponse<BlockedCountryResponse>.Fail(message));

            return Ok(ApiResponse<BlockedCountryResponse>.Ok(data!, message));
        }

        [HttpDelete("block/{countryCode}")]
        [ProducesResponseType(typeof(ApiResponse<object>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 404)]
        public IActionResult UnblockCountry([FromRoute] string countryCode)
        {
            var (success, message) = _countryService.UnblockCountry(countryCode);

            if (!success)
                return NotFound(ApiResponse<object>.Fail(message));

            return Ok(ApiResponse<object>.Ok(new { }, message));
        }

        [HttpGet("blocked")]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<BlockedCountryResponse>>), 200)]
        public IActionResult GetBlockedCountries(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null)
        {
            var result = _countryService.GetBlockedCountries(page, pageSize, search);
            return Ok(ApiResponse<PagedResponse<BlockedCountryResponse>>.Ok(result));
        }

        [HttpPost("temporal-block")]
        [ProducesResponseType(typeof(ApiResponse<BlockedCountryResponse>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 409)]
        [ProducesResponseType(typeof(ApiResponse<object>), 400)]
        public async Task<IActionResult> TemporalBlock([FromBody] TemporalBlockRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<object>.Fail(
                    string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage))));

            var (success, message, data) = await _countryService.TemporalBlockAsync(
                request.CountryCode, request.DurationMinutes);

            if (!success)
                return Conflict(ApiResponse<BlockedCountryResponse>.Fail(message));

            return Ok(ApiResponse<BlockedCountryResponse>.Ok(data!, message));
        }
    }
}
