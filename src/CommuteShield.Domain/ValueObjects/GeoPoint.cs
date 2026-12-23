namespace CommuteShield.Domain.ValueObjects;

/// <summary>
/// Pure WGS-84 geographic coordinate (SRID 4326) with zero infrastructure dependencies.
/// Mapped to PostGIS geometry(Point, 4326) in Infrastructure.
/// </summary>
public readonly record struct GeoPoint(double Latitude, double Longitude);
