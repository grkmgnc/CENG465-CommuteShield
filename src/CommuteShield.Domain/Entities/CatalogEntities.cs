using CommuteShield.Domain.Enums;
using CommuteShield.Domain.ValueObjects;

namespace CommuteShield.Domain.Entities;

public sealed class TransitRoute
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string City { get; set; } = string.Empty;
    public string LineCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Corridor { get; set; } = string.Empty;
    public TransitMode Mode { get; set; } = TransitMode.Bus;
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public ICollection<RouteStop> RouteStops { get; set; } = new List<RouteStop>();
    public ICollection<ScheduledArrival> ScheduledArrivals { get; set; } = new List<ScheduledArrival>();
}

public sealed class Stop
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string ExternalStopId { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public GeoPoint Location { get; set; }

    public ICollection<RouteStop> RouteStops { get; set; } = new List<RouteStop>();
}

public sealed class RouteStop
{
    public Guid RouteId { get; set; }
    public Guid StopId { get; set; }
    public int DirectionId { get; set; }
    public int StopSequence { get; set; }
    public int TypicalOffsetSeconds { get; set; }

    public TransitRoute? Route { get; set; }
    public Stop? Stop { get; set; }
}

public sealed class ScheduledArrival
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RouteId { get; set; }
    public Guid StopId { get; set; }
    public string TripId { get; set; } = string.Empty;
    public DayType DayType { get; set; }
    public TimeOnly ScheduledTime { get; set; }
    public int? HeadwaySeconds { get; set; }

    public TransitRoute? Route { get; set; }
    public Stop? Stop { get; set; }
}
