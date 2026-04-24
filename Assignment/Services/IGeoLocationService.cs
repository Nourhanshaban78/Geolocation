using Assignment.Enities;

namespace Assignment.Services
{
    public interface IGeoLocationService
    {
        Task<GeoLocationResult?> LookupIpAsync(string ipAddress);
    }
}
