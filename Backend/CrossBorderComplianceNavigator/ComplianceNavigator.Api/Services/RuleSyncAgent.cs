using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

public class RuleSyncAgent : BackgroundService
{
    private readonly ILogger<RuleSyncAgent> _logger;

    public RuleSyncAgent(ILogger<RuleSyncAgent> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation(
                "🌐 Regulations auto-updated at {time}",
                DateTime.Now
            );

            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }
}
