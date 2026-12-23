using CommuteShield.Domain.Entities;
using CommuteShield.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NetTopologySuite.Geometries;

namespace CommuteShield.Infrastructure.Persistence;

public sealed class CommuteShieldDbContext : DbContext
{
    private const int Wgs84Srid = 4326;

    public CommuteShieldDbContext(DbContextOptions<CommuteShieldDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<ApiKey> ApiKeys => Set<ApiKey>();
    public DbSet<TransitRoute> Routes => Set<TransitRoute>();
    public DbSet<Stop> Stops => Set<Stop>();
    public DbSet<RouteStop> RouteStops => Set<RouteStop>();
    public DbSet<ScheduledArrival> ScheduledArrivals => Set<ScheduledArrival>();
    public DbSet<ArrivalObservation> ArrivalObservations => Set<ArrivalObservation>();
    public DbSet<ReliabilitySnapshot> ReliabilitySnapshots => Set<ReliabilitySnapshot>();
    public DbSet<Incident> Incidents => Set<Incident>();
    public DbSet<IncidentVote> IncidentVotes => Set<IncidentVote>();
    public DbSet<AlertSubscription> AlertSubscriptions => Set<AlertSubscription>();
    public DbSet<DataSourceStatus> DataSourceStatuses => Set<DataSourceStatus>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasPostgresExtension("postgis");

        var geoPointConverter = new ValueConverter<GeoPoint, Point>(
            v => new Point(v.Longitude, v.Latitude) { SRID = Wgs84Srid },
            p => new GeoPoint(p.Y, p.X));

        var nullableGeoPointConverter = new ValueConverter<GeoPoint?, Point?>(
            v => v.HasValue ? new Point(v.Value.Longitude, v.Value.Latitude) { SRID = Wgs84Srid } : null,
            p => p != null ? new GeoPoint(p.Y, p.X) : null);

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Email).HasMaxLength(256).IsRequired();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.PasswordHash).HasMaxLength(512).IsRequired();
            entity.Property(e => e.Role).HasConversion<string>().HasMaxLength(32).IsRequired();
            entity.Property(e => e.TrustScore).HasPrecision(4, 2);
            entity.Property(e => e.Tier).HasMaxLength(32).IsRequired();
        });

        modelBuilder.Entity<ApiKey>(entity =>
        {
            entity.ToTable("api_keys");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.KeyPrefix).HasMaxLength(16).IsRequired();
            entity.Property(e => e.KeyHash).HasMaxLength(64).IsRequired();
            entity.HasIndex(e => e.KeyHash).IsUnique();
            entity.Property(e => e.Tier).HasMaxLength(32).IsRequired();
            entity.HasOne(e => e.User)
                .WithMany(u => u.ApiKeys)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TransitRoute>(entity =>
        {
            entity.ToTable("routes");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.City).HasMaxLength(64).IsRequired();
            entity.Property(e => e.LineCode).HasMaxLength(32).IsRequired();
            entity.Property(e => e.Name).HasMaxLength(256).IsRequired();
            entity.Property(e => e.Corridor).HasMaxLength(128).IsRequired();
            entity.Property(e => e.Mode).HasConversion<string>().HasMaxLength(16).IsRequired();
            entity.HasIndex(e => new { e.City, e.LineCode }).IsUnique();
        });

        modelBuilder.Entity<Stop>(entity =>
        {
            entity.ToTable("stops");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ExternalStopId).HasMaxLength(64).IsRequired();
            entity.Property(e => e.City).HasMaxLength(64).IsRequired();
            entity.Property(e => e.Name).HasMaxLength(256).IsRequired();
            entity.Property(e => e.Location)
                .HasConversion(geoPointConverter)
                .HasColumnType("geometry(Point, 4326)")
                .IsRequired();
            entity.HasIndex(e => new { e.City, e.ExternalStopId }).IsUnique();
            entity.HasIndex(e => e.Location).HasMethod("gist");
        });

        modelBuilder.Entity<RouteStop>(entity =>
        {
            entity.ToTable("route_stops");
            entity.HasKey(e => new { e.RouteId, e.DirectionId, e.StopSequence });
            entity.HasOne(e => e.Route)
                .WithMany(r => r.RouteStops)
                .HasForeignKey(e => e.RouteId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Stop)
                .WithMany(s => s.RouteStops)
                .HasForeignKey(e => e.StopId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ScheduledArrival>(entity =>
        {
            entity.ToTable("scheduled_arrivals");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.TripId).HasMaxLength(64).IsRequired();
            entity.Property(e => e.DayType).HasConversion<string>().HasMaxLength(24).IsRequired();
            entity.HasIndex(e => new { e.RouteId, e.StopId, e.DayType, e.ScheduledTime });
        });

        modelBuilder.Entity<ArrivalObservation>(entity =>
        {
            entity.ToTable("arrival_observations");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Provider).HasMaxLength(32).IsRequired();
            entity.Property(e => e.VehicleId).HasMaxLength(64).IsRequired();
            entity.Property(e => e.DataSource).HasConversion<string>().HasMaxLength(16).IsRequired();

            // SPEC.md §2 & §5: Idempotency key for INSERT ... ON CONFLICT DO NOTHING
            entity.HasIndex(e => new { e.Provider, e.VehicleId, e.StopId, e.ScheduledArrivalUtc })
                .HasDatabaseName("ux_arrival_observations_idempotency")
                .IsUnique();

            entity.HasIndex(e => new { e.RouteId, e.StopId, e.ObservedArrivalUtc });
        });

        modelBuilder.Entity<ReliabilitySnapshot>(entity =>
        {
            entity.ToTable("reliability_snapshots");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.DayType).HasConversion<string>().HasMaxLength(24).IsRequired();
            entity.Property(e => e.AggregationLevel).HasConversion<string>().HasMaxLength(24).IsRequired();
            entity.Property(e => e.DataSource).HasConversion<string>().HasMaxLength(16).IsRequired();
            entity.HasIndex(e => new { e.RouteId, e.StopId, e.HourOfDay, e.DayType, e.AggregationLevel });
        });

        modelBuilder.Entity<Incident>(entity =>
        {
            entity.ToTable("incidents");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Type).HasConversion<string>().HasMaxLength(24).IsRequired();
            entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(24).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(1000).IsRequired();
            entity.Property(e => e.ConfidenceScore).HasPrecision(5, 2);
            entity.Property(e => e.Location)
                .HasConversion(nullableGeoPointConverter)
                .HasColumnType("geometry(Point, 4326)");
            entity.HasIndex(e => e.Location).HasMethod("gist");
            entity.HasIndex(e => new { e.RouteId, e.Status, e.ExpiresAt });
        });

        modelBuilder.Entity<IncidentVote>(entity =>
        {
            entity.ToTable("incident_votes");
            entity.HasKey(e => new { e.IncidentId, e.UserId });
            entity.Property(e => e.VoteType).HasConversion<string>().HasMaxLength(16).IsRequired();
            entity.Property(e => e.WeightSnapshot).HasPrecision(4, 2);
            entity.HasOne(e => e.Incident)
                .WithMany(i => i.Votes)
                .HasForeignKey(e => e.IncidentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AlertSubscription>(entity =>
        {
            entity.ToTable("alert_subscriptions");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.WebhookUrl).HasMaxLength(512).IsRequired();
            entity.Property(e => e.SigningSecret).HasMaxLength(256).IsRequired();
            entity.Property(e => e.EventTypes).HasMaxLength(64).IsRequired();
            entity.HasIndex(e => new { e.RouteId, e.IsActive });
        });

        modelBuilder.Entity<DataSourceStatus>(entity =>
        {
            entity.ToTable("data_source_statuses");
            entity.HasKey(e => e.Provider);
            entity.Property(e => e.Provider).HasMaxLength(32).IsRequired();
            entity.Property(e => e.Mode).HasConversion<string>().HasMaxLength(16).IsRequired();
            entity.Property(e => e.CircuitState).HasConversion<string>().HasMaxLength(16).IsRequired();
        });
    }
}
