using Assignment.Enities;
using Newtonsoft.Json.Linq;


namespace Assignment.Services
{
    public class IpApiGeoLocationService : IGeoLocationService
    {

        private readonly HttpClient _httpClient;
        private readonly ILogger<IpApiGeoLocationService> _logger;
        private readonly string _apiKey;

        public IpApiGeoLocationService(
            HttpClient httpClient,
            IConfiguration configuration,
            ILogger<IpApiGeoLocationService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
            _apiKey = configuration["GeoLocation:ApiKey"] ?? string.Empty;
        }

        public async Task<GeoLocationResult?> LookupIpAsync(string ipAddress)
        {
            try
            {
                
                var url = string.IsNullOrWhiteSpace(_apiKey)
                    ? $"https://ipapi.co/{ipAddress}/json/"
                    : $"https://ipapi.co/{ipAddress}/json/?key={_apiKey}";

                var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("GeoLocation API returned {StatusCode} for IP {IP}",
                        response.StatusCode, ipAddress);
                    return null;
                }

                var json = await response.Content.ReadAsStringAsync();
                var obj = JObject.Parse(json);

                if (obj["error"]?.Value<bool>() == true)
                {
                    _logger.LogWarning("GeoLocation API error for IP {IP}: {Reason}",
                        ipAddress, obj["reason"]?.ToString());
                    return null;
                }

                return new GeoLocationResult
                {
                    IpAddress = obj["ip"]?.ToString() ?? ipAddress,
                    CountryCode = obj["country_code"]?.ToString() ?? string.Empty,
                    CountryName = obj["country_name"]?.ToString() ?? string.Empty,
                    City = obj["city"]?.ToString() ?? string.Empty,
                    Region = obj["region"]?.ToString() ?? string.Empty,
                    Isp = obj["org"]?.ToString() ?? string.Empty,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to lookup IP {IP}", ipAddress);
                return null;
            }
        }
    }
    }
