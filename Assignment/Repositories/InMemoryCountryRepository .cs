using Assignment.Enities;
using System.Collections.Concurrent;

namespace Assignment.Repositories
{
    public class InMemoryCountryRepository:ICountryRepository
    {
        private readonly ConcurrentDictionary<string, BlockedCountry> _permanentBlocks = new();
        private readonly ConcurrentDictionary<string, BlockedCountry> _temporalBlocks = new();

        public bool AddBlockedCountry(BlockedCountry country)
        {
            var key = country.CountryCode.ToUpper();
            return _permanentBlocks.TryAdd(key, country);
        }

        public bool RemoveBlockedCountry(string countryCode)
        {
            var key = countryCode.ToUpper();
            return _permanentBlocks.TryRemove(key, out _);
        }

        public BlockedCountry? GetBlockedCountry(string countryCode)
        {
            var key = countryCode.ToUpper();
            _permanentBlocks.TryGetValue(key, out var country);
            return country;
        }

        public IEnumerable<BlockedCountry> GetAllBlockedCountries()
        {
            var temporal = _temporalBlocks.Values
                .Where(t => t.ExpiresAt > DateTime.UtcNow);

            return _permanentBlocks.Values.Concat(temporal);
        }

        public bool IsBlocked(string countryCode)
        {
            var key = countryCode.ToUpper();

            if (_permanentBlocks.ContainsKey(key))
                return true;

            if (_temporalBlocks.TryGetValue(key, out var temporal))
                return temporal.ExpiresAt > DateTime.UtcNow;

            return false;
        }

        public bool AddTemporalBlock(BlockedCountry country)
        {
            var key = country.CountryCode.ToUpper();
            if (_temporalBlocks.TryGetValue(key, out var existing) && existing.ExpiresAt > DateTime.UtcNow)
                return false;

            _temporalBlocks[key] = country;
            return true;
        }

        public IEnumerable<BlockedCountry> GetExpiredTemporalBlocks() =>
            _temporalBlocks.Values.Where(t => t.ExpiresAt <= DateTime.UtcNow);

        public void RemoveExpiredTemporalBlocks()
        {
            var expired = GetExpiredTemporalBlocks().ToList();
            foreach (var item in expired)
                _temporalBlocks.TryRemove(item.CountryCode.ToUpper(), out _);
        }
    }
}
