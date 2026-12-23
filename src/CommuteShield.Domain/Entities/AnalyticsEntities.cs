using CommuteShield.Domain.Enums;

namespace CommuteShield.Domain.Entities;

public sealed class ArrivalObservation
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Provider { get; set; } = string.Empty;
    public string VehicleId { get; set; } = string.Empty;
    public Guid RouteId { get; set; }
    public Guid StopId { get; set; }
    public DateTimeOffset ScheduledArrivalUtc { get; set; }
    public DateTimeOffset ObservedArrivalUtc { get; set; }
    public double DelayMinutes { get; set; }
    public DataSourceKind DataSource { get; set; } = DataSourceKind.Live;
    public int PollingUncertaintySeconds { get; set; }
    public DateTimeOffset IngestedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class ReliabilitySnapshot
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RouteId { get; set; }
    public Guid? StopId { get; set; }
    public int? HourOfDay { get; set; }
    public DayType DayType { get; set; }
    public AggregationLevel AggregationLevel { get; set; }
    public int SampleSize { get; set; }
    public double OnTimeRate { get; set; }
    public double P50DelayMinutes { get; set; }
    public double P90DelayMinutes { get; set; }
    public double MissingTripRate { get; set; }
    public double ReliabilityScore { get; set; }
    public DataSourceKind DataSource { get; set; }
    public DateTimeOffset ComputedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class DataSourceStatus
{
    public string Provider { get; set; } = string.Empty;
    public DataSourceKind Mode { get; set; } = DataSourceKind.Live;
    public CircuitState CircuitState { get; set; } = CircuitState.Closed;
    public int ConsecutiveFailures { get; set; }
    public DateTimeOffset? LastSuccessfulPollUtc { get; set; }
    public int LagSeconds { get; set; }
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}
