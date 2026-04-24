using Assignment.Repositories;
using Assignment.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Assignment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LogsController : ControllerBase
    {
        private readonly ILogRepository _logRepo;

        public LogsController(ILogRepository logRepo)
        {
            _logRepo = logRepo;
        }

        [HttpGet("blocked-attempts")]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<BlockedAttemptLogResponse>>), 200)]
        public IActionResult GetBlockedAttempts(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var all = _logRepo.GetAllLogs().ToList();
            var totalCount = all.Count;

            var data = all
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(l => new BlockedAttemptLogResponse
                {
                    IpAddress = l.IpAddress,
                    Timestamp = l.Timestamp,
                    CountryCode = l.CountryCode,
                    CountryName = l.CountryName,
                    IsBlocked = l.IsBlocked,
                    UserAgent = l.UserAgent,
                })
                .ToList();

            var paged = new PagedResponse<BlockedAttemptLogResponse>
            {
                Data = data,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
            };

            return Ok(ApiResponse<PagedResponse<BlockedAttemptLogResponse>>.Ok(paged));
        }
    }
}
