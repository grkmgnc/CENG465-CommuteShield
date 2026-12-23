using CommuteShield.Application.Options;
using Microsoft.Extensions.Options;

namespace CommuteShield.AlertDispatcher;

public sealed class AlertDispatcherWorker : BackgroundService
{
    private readonly ILogger<AlertDispatcherWorker> _logger;
    private readonly WebhookOptions _webhookOptions;

    public AlertDispatcherWorker(
        ILogger<AlertDispatcherWorker> logger,
        IOptions<WebhookOptions> webhookOptions)
    {
        _logger = logger;
        _webhookOptions = webhookOptions.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "CommuteShield.AlertDispatcher started (signature header: {Header}, max retries: {MaxRetries})",
            _webhookOptions.SignatureHeader,
            _webhookOptions.MaxRetries);

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}
