namespace CommuteShield.Domain.Enums;

public enum UserRole
{
    Commuter = 0,
    VerifiedReporter = 1,
    Partner = 2,
    Admin = 3
}

public enum DataSourceKind
{
    Live = 0,
    Replay = 1,
    Simulated = 2
}

public enum TransitMode
{
    Bus = 0,
    Metro = 1,
    Tram = 2
}

public enum DayType
{
    Weekday = 0,
    Saturday = 1,
    SundayHoliday = 2
}

public enum AggregationLevel
{
    Exact = 0,
    PeakBucket = 1,
    LinePeakBucket = 2,
    Line = 3
}

public enum IncidentType
{
    Crowding = 0,
    Breakdown = 1,
    Detour = 2,
    Cancellation = 3
}

public enum IncidentStatus
{
    Pending = 0,
    Verified = 1,
    Rejected = 2,
    Expired = 3
}

public enum VoteType
{
    Confirm = 0,
    Dispute = 1
}

public enum CircuitState
{
    Closed = 0,
    Open = 1,
    HalfOpen = 2
}
