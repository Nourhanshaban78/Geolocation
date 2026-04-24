using Assignment.Enities;

namespace Assignment.Repositories
{
    public interface ICountryRepository
    {
        bool AddBlockedCountry(BlockedCountry country);
        bool RemoveBlockedCountry(string countryCode);
        BlockedCountry? GetBlockedCountry(string countryCode);
        IEnumerable<BlockedCountry> GetAllBlockedCountries();
        bool IsBlocked(string countryCode);
        bool AddTemporalBlock(BlockedCountry country);
        IEnumerable<BlockedCountry> GetExpiredTemporalBlocks();
        void RemoveExpiredTemporalBlocks();
    }
}
