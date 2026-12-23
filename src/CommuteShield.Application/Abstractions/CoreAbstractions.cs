using CommuteShield.Domain.Enums;

namespace CommuteShield.Application.Abstractions;

public sealed record VehiclePositionSample(
    string Provider,
    string City,
    string LineCode,
    string VehicleId,
    double Latitude,
    double Longitude,
    DateTimeOffset ObservedAtUtc,
    DataSourceKind DataSource,
    int PollingUncertaintySeconds);

public interface ITransitDataProvider
{
    string ProviderName { get; }
    DataSourceKind DataSourceKind { get; }

    Task<IReadOnlyList<VehiclePositionSample>> FetchVehiclePositionsAsync(
        string lineCode,
        CancellationToken cancellationToken = default);
}

public interface IEventPublisher
{
    Task PublishAsync<TEvent>(
        string exchange,
        string routingKey,
        TEvent payload,
        string correlationId,
        CancellationToken cancellationToken = default);
}

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
