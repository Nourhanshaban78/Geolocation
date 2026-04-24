using Assignment.Enities;

namespace Assignment.Repositories
{
    public interface ILogRepository
    {
        void AddLog(BlockedAttemptLog log);
        IEnumerable<BlockedAttemptLog> GetAllLogs();
    }
}
