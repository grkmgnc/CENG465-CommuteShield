namespace CommuteShield.Application.Options;

public sealed class ReliabilityOptions
{
    public const string SectionName = "Reliability";

    public double OnTimeWeight { get; set; } = 0.50;
    public double P90DelayWeight { get; set; } = 0.30;
    public double MissingTripWeight { get; set; } = 0.20;
    public double OnTimeEarlyMinutes { get; set; } = -1.0;
    public double OnTimeLateMinutes { get; set; } = 5.0;
    public double P90CapMinutes { get; set; } = 20.0;
    public int SlidingWindowDays { get; set; } = 28;
    public int MinimumSampleSize { get; set; } = 30;
    public double GeofenceRadiusMeters { get; set; } = 30.0;
}

public sealed class TransferRiskOptions
{
    public const string SectionName = "TransferRisk";

    public int MonteCarloTrials { get; set; } = 10_000;
    public double TargetOnTimeProbability { get; set; } = 0.90;
}

public sealed class IncidentOptions
{
    public const string SectionName = "Incidents";

    public decimal DefaultCommuterTrust { get; set; } = 0.50m;
    public decimal VerifiedReporterTrust { get; set; } = 0.90m;
    public decimal MinTrustScore { get; set; } = 0.10m;
    public decimal MaxTrustScore { get; set; } = 1.00m;
    public decimal VerificationThreshold { get; set; } = 1.50m;
    public decimal RejectionThreshold { get; set; } = 0.00m;
    public int ExpirationMinutes { get; set; } = 45;
    public decimal ConfirmedTrustDelta { get; set; } = 0.05m;
    public decimal RejectedTrustDelta { get; set; } = -0.10m;
}

public sealed class IngestionOptions
{
    public const string SectionName = "Ingestion";

    public string ActiveProvider { get; set; } = "eshot";
    public int PollIntervalSeconds { get; set; } = 30;
    public int LeaseExpirySeconds { get; set; } = 30;
    public int LeaseRenewalSeconds { get; set; } = 10;
    public int CircuitBreakerFailureThreshold { get; set; } = 5;
    public int CircuitBreakerCooldownSeconds { get; set; } = 60;
    public string[] PilotLines { get; set; } = ["446"];
}

public sealed class RabbitMqOptions
{
    public const string SectionName = "RabbitMq";

    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string Username { get; set; } = "guest";
    public string Password { get; set; } = "guest";
    public string ArrivalsExchange { get; set; } = "transit.arrivals";
    public string AlertsExchange { get; set; } = "transit.alerts";
    public string DeadLetterQueue { get; set; } = "commuteshield.dlq";
    public int PartitionQueueCount { get; set; } = 8;
    public int MaxRetries { get; set; } = 3;
}

public sealed class RedisOptions
{
    public const string SectionName = "Redis";

    public string ConnectionString { get; set; } = "localhost:6379";
    public int LiveArrivalsTtlSeconds { get; set; } = 30;
    public int ReliabilityScoreTtlSeconds { get; set; } = 300;
}

public sealed class WebhookOptions
{
    public const string SectionName = "Webhooks";

    public string SignatureHeader { get; set; } = "X-CommuteShield-Signature";
    public int MaxRetries { get; set; } = 3;
    public int TimeoutSeconds { get; set; } = 10;
}
