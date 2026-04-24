using Assignment.Responses;

namespace Assignment.Services
{
    public interface ICountryService
    {
        Task<(bool Success, string Message, BlockedCountryResponse? Data)> BlockCountryAsync(string countryCode);
        (bool Success, string Message) UnblockCountry(string countryCode);
        PagedResponse<BlockedCountryResponse> GetBlockedCountries(int page, int pageSize, string? search);
        Task<(bool Success, string Message, BlockedCountryResponse? Data)> TemporalBlockAsync(string countryCode, int durationMinutes);
        bool IsCountryBlocked(string countryCode);
    }
}
