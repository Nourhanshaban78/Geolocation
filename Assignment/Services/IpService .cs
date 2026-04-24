using Assignment.Enities;
using Assignment.Repositories;
using Assignment.Responses;
using System.Net;

namespace Assignment.Services
{
    public class IpService : IIpService
    {
        private readonly IGeoLocationService _geoService;
        private readonly ICountryService _countryService;
        private readonly ILogRepository _logRepo;

        public IpService(
            IGeoLocationService geoService,
            ICountryService countryService,
            ILogRepository logRepo)
        {
            _geoService = geoService;
            _countryService = countryService;
            _logRepo = logRepo;
        }

        public async Task<GeoLocationResponse?> LookupAsync(string ipAddress)
        {
            if (!IsValidIp(ipAddress))
                return null;

            var result = await _geoService.LookupIpAsync(ipAddress);
            if (result is null) return null;

            return new GeoLocationResponse
            {
                IpAddress = result.IpAddress,
                CountryCode = result.CountryCode,
                CountryName = result.CountryName,
                Isp = result.Isp,
                City = result.City,
                Region = result.Region,
            };
        }

        public async Task<IpBlockCheckResponse> CheckBlockAsync(string ipAddress, string userAgent)
        {
            var geoResult = await _geoService.LookupIpAsync(ipAddress);

            var countryCode = geoResult?.CountryCode ?? string.Empty;
            var countryName = geoResult?.CountryName ?? string.Empty;
            var isBlocked = !string.IsNullOrEmpty(countryCode) && _countryService.IsCountryBlocked(countryCode);

            _logRepo.AddLog(new BlockedAttemptLog
            {
                IpAddress = ipAddress,
                CountryCode = countryCode,
                CountryName = countryName,
                IsBlocked = isBlocked,
                UserAgent = userAgent,
                Timestamp = DateTime.UtcNow,
            });

            return new IpBlockCheckResponse
            {
                IpAddress = ipAddress,
                CountryCode = countryCode,
                CountryName = countryName,
                IsBlocked = isBlocked,
                Message = isBlocked
                    ? $"Access denied. Your country ({countryName}) is blocked."
                    : "Access allowed.",
            };
        }

        public static bool IsValidIp(string ip)
        {
            if (string.IsNullOrWhiteSpace(ip)) return false;
            return IPAddress.TryParse(ip, out _);
        }
    }
}
