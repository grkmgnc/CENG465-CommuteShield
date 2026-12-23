using CommuteShield.Domain.Enums;
using CommuteShield.Domain.ValueObjects;

namespace CommuteShield.Domain.Entities;

public sealed class Incident
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RouteId { get; set; }
    public Guid? StopId { get; set; }
    public Guid ReporterId { get; set; }
    public IncidentType Type { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal ConfidenceScore { get; set; }
    public IncidentStatus Status { get; set; } = IncidentStatus.Pending;
    public GeoPoint? Location { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public ICollection<IncidentVote> Votes { get; set; } = new List<IncidentVote>();
}

public sealed class IncidentVote
{
    public Guid IncidentId { get; set; }
    public Guid UserId { get; set; }
    public VoteType VoteType { get; set; }
    public decimal WeightSnapshot { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public Incident? Incident { get; set; }
}

public sealed class AlertSubscription
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public Guid RouteId { get; set; }
    public string WebhookUrl { get; set; } = string.Empty;
    public string SigningSecret { get; set; } = string.Empty;
    public string EventTypes { get; set; } = "delay,incident";
    public double? DelayThresholdMinutes { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
