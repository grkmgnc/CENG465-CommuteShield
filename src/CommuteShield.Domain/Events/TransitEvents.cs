using CommuteShield.Domain.Enums;

namespace CommuteShield.Domain.Events;

/// <summary>
/// Published by pollers (or external ingest) to the consistent-hash exchange keyed by VehicleId.
/// </summary>
public sealed record VehiclePositionEvent(
    string Provider,
    string City,
    string LineCode,
    string VehicleId,
    double Latitude,
    double Longitude,
    DateTimeOffset ObservedAtUtc,
    DataSourceKind DataSource,
    int PollingUncertaintySeconds,
    string CorrelationId);

/// <summary>
/// Published by reliability workers when sliding-window stats are recomputed for cache refresh.
/// </summary>
public sealed record ReliabilityUpdatedEvent(
    Guid RouteId,
    string LineCode,
    DateTimeOffset ComputedAtUtc,
    DataSourceKind DataSource,
    string CorrelationId);

/// <summary>
/// Published when a delay threshold is exceeded or an incident reaches Verified status.
/// Consumed by CommuteShield.AlertDispatcher for HMAC-SHA256 webhook delivery.
/// </summary>
public sealed record AlertTriggeredEvent(
    Guid AlertId,
    Guid RouteId,
    string LineCode,
    string EventType,
    string Summary,
    double? DelayMinutes,
    Guid? IncidentId,
    DateTimeOffset OccurredAtUtc,
    string CorrelationId);
