using CommuteShield.Application.Options;
using Microsoft.Extensions.Options;

namespace CommuteShield.Worker;

public sealed class ReliabilityConsumerWorker : BackgroundService
{
    private readonly ILogger<ReliabilityConsumerWorker> _logger;
    private readonly RabbitMqOptions _rabbitMqOptions;

    public ReliabilityConsumerWorker(
        ILogger<ReliabilityConsumerWorker> logger,
        IOptions<RabbitMqOptions> rabbitMqOptions)
    {
        _logger = logger;
        _rabbitMqOptions = rabbitMqOptions.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "CommuteShield.Worker started targeting exchange {Exchange} across {QueueCount} partition queues",
            _rabbitMqOptions.ArrivalsExchange,
            _rabbitMqOptions.PartitionQueueCount);

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}
