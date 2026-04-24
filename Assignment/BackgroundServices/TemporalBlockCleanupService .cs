using Assignment.Repositories;

namespace Assignment.BackgroundServices
{
    public class TemporalBlockCleanupService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<TemporalBlockCleanupService> _logger;
        private static readonly TimeSpan _interval = TimeSpan.FromMinutes(5);

        public TemporalBlockCleanupService(
            IServiceProvider serviceProvider,
            ILogger<TemporalBlockCleanupService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Temporal block cleanup service started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(_interval, stoppingToken);

                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var repo = scope.ServiceProvider.GetRequiredService<ICountryRepository>();

                    var expired = repo.GetExpiredTemporalBlocks().ToList();

                    if (expired.Count > 0)
                    {
                        repo.RemoveExpiredTemporalBlocks();
                        _logger.LogInformation(
                            "Cleanup: removed {Count} expired temporal block(s): {Codes}",
                            expired.Count,
                            string.Join(", ", expired.Select(e => e.CountryCode)));
                    }
                    else
                    {
                        _logger.LogDebug("Cleanup: no expired temporal blocks found.");
                    }
                }
                catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
                {
                    _logger.LogError(ex, "Error during temporal block cleanup.");
                }
            }
        }
    }
}
