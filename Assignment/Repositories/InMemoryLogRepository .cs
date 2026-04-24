using Assignment.Enities;
using System.Collections.Concurrent;

namespace Assignment.Repositories
{
    public class InMemoryLogRepository : ILogRepository
    {
        private readonly ConcurrentBag<BlockedAttemptLog> _logs = new();

        public void AddLog(BlockedAttemptLog log) => _logs.Add(log);

        public IEnumerable<BlockedAttemptLog> GetAllLogs() =>
            _logs.OrderByDescending(l => l.Timestamp);
    }
}
