using Assignment.Enities;
using Assignment.Repositories;
using Assignment.Responses;

namespace Assignment.Services
{
    public class CountryService : ICountryService
    {
        private readonly ICountryRepository _repo;
        private readonly IGeoLocationService _geoService;

        private static readonly Dictionary<string, string> _knownCountries = new(StringComparer.OrdinalIgnoreCase)
        {
            ["US"] = "United States",
            ["GB"] = "United Kingdom",
            ["EG"] = "Egypt",
            ["DE"] = "Germany",
            ["FR"] = "France",
            ["JP"] = "Japan",
            ["CN"] = "China",
            ["RU"] = "Russia",
            ["CA"] = "Canada",
            ["AU"] = "Australia",
            ["IN"] = "India",
            ["BR"] = "Brazil",
            ["MX"] = "Mexico",
            ["IT"] = "Italy",
            ["ES"] = "Spain",
            ["KR"] = "South Korea",
            ["SA"] = "Saudi Arabia",
            ["AE"] = "United Arab Emirates",
            ["TR"] = "Turkey",
            ["NG"] = "Nigeria",
            ["ZA"] = "South Africa",
        };

        public CountryService(ICountryRepository repo, IGeoLocationService geoService)
        {
            _repo = repo;
            _geoService = geoService;
        }

        public async Task<(bool Success, string Message, BlockedCountryResponse? Data)> BlockCountryAsync(string countryCode)
        {
            var code = countryCode.ToUpper();

            if (!IsValidCountryCode(code))
                return (false, $"Invalid country code '{code}'.", null);

            var countryName = await ResolveCountryNameAsync(code);

            var country = new BlockedCountry
            {
                CountryCode = code,
                CountryName = countryName,
                BlockedAt = DateTime.UtcNow,
                IsTemporal = false,
            };

            if (!_repo.AddBlockedCountry(country))
                return (false, $"Country '{code}' is already blocked.", null);

            return (true, $"Country '{code}' blocked successfully.", ToResponse(country));
        }

        public (bool Success, string Message) UnblockCountry(string countryCode)
        {
            var code = countryCode.ToUpper();

            if (!_repo.RemoveBlockedCountry(code))
                return (false, $"Country '{code}' is not in the blocked list.");

            return (true, $"Country '{code}' unblocked successfully.");
        }

        public PagedResponse<BlockedCountryResponse> GetBlockedCountries(int page, int pageSize, string? search)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var query = _repo.GetAllBlockedCountries().AsEnumerable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(c =>
                    c.CountryCode.ToLower().Contains(s) ||
                    c.CountryName.ToLower().Contains(s));
            }

            var totalCount = query.Count();

            var data = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(ToResponse)
                .ToList();

            return new PagedResponse<BlockedCountryResponse>
            {
                Data = data,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
            };
        }

        public async Task<(bool Success, string Message, BlockedCountryResponse? Data)> TemporalBlockAsync(
            string countryCode, int durationMinutes)
        {
            var code = countryCode.ToUpper();

            if (!IsValidCountryCode(code))
                return (false, $"Invalid country code '{code}'.", null);

            var countryName = await ResolveCountryNameAsync(code);

            var country = new BlockedCountry
            {
                CountryCode = code,
                CountryName = countryName,
                BlockedAt = DateTime.UtcNow,
                IsTemporal = true,
                ExpiresAt = DateTime.UtcNow.AddMinutes(durationMinutes),
            };

            if (!_repo.AddTemporalBlock(country))
                return (false, $"Country '{code}' is already temporarily blocked.", null);

            return (true, $"Country '{code}' temporarily blocked for {durationMinutes} minute(s).", ToResponse(country));
        }

        public bool IsCountryBlocked(string countryCode) =>
            _repo.IsBlocked(countryCode.ToUpper());


        private static bool IsValidCountryCode(string code)
        {
            return code.Length == 2 && code.All(char.IsLetter);
        }

        private async Task<string> ResolveCountryNameAsync(string code)
        {
            if (_knownCountries.TryGetValue(code, out var name))
                return name;

            return code; 
        }

        private static BlockedCountryResponse ToResponse(BlockedCountry c) => new()
        {
            CountryCode = c.CountryCode,
            CountryName = c.CountryName,
            BlockedAt = c.BlockedAt,
            IsTemporal = c.IsTemporal,
            ExpiresAt = c.ExpiresAt,
        };
    }
}
