using CommuteShield.Application.Options;
using Microsoft.Extensions.Options;

namespace CommuteShield.Poller;

public sealed class PollerWorker : BackgroundService
{
    private readonly ILogger<PollerWorker> _logger;
    private readonly IngestionOptions _options;

    public PollerWorker(ILogger<PollerWorker> logger, IOptions<IngestionOptions> options)
    {
        _logger = logger;
        _options = options.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "CommuteShield.Poller started with provider {Provider} (poll interval {IntervalSeconds}s)",
            _options.ActiveProvider,
            _options.PollIntervalSeconds);

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromSeconds(_options.PollIntervalSeconds), stoppingToken);
        }
    }
}
