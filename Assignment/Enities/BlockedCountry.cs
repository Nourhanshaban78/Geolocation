namespace Assignment.Enities
{
    public class BlockedCountry
    {
        public string CountryCode { get; set; } = string.Empty;
        public string CountryName { get; set; } = string.Empty;
        public DateTime BlockedAt { get; set; } = DateTime.UtcNow;
        public bool IsTemporal { get; set; }
        public DateTime? ExpiresAt { get; set; }
    }
}
