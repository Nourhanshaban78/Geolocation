using Assignment.Responses;

namespace Assignment.Services
{
    public interface IIpService
    {
        Task<GeoLocationResponse?> LookupAsync(string ipAddress);
        Task<IpBlockCheckResponse> CheckBlockAsync(string ipAddress, string userAgent);
    }
}
