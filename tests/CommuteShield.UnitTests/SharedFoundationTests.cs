using System.Net;
using CommuteShield.Application.Common;
using CommuteShield.Application.Options;
using CommuteShield.Domain.Entities;
using CommuteShield.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CommuteShield.UnitTests;

public sealed class SharedFoundationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public SharedFoundationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public void Options_DefaultThresholds_MatchSpec()
    {
        var reliability = new ReliabilityOptions();
        Assert.Equal(0.50, reliability.OnTimeWeight);
        Assert.Equal(0.30, reliability.P90DelayWeight);
        Assert.Equal(0.20, reliability.MissingTripWeight);
        Assert.Equal(-1.0, reliability.OnTimeEarlyMinutes);
        Assert.Equal(5.0, reliability.OnTimeLateMinutes);
        Assert.Equal(20.0, reliability.P90CapMinutes);
        Assert.Equal(28, reliability.SlidingWindowDays);
        Assert.Equal(30, reliability.MinimumSampleSize);
        Assert.Equal(30.0, reliability.GeofenceRadiusMeters);

        var transfer = new TransferRiskOptions();
        Assert.Equal(10_000, transfer.MonteCarloTrials);

        var incidents = new IncidentOptions();
        Assert.Equal(0.50m, incidents.DefaultCommuterTrust);
        Assert.Equal(0.90m, incidents.VerifiedReporterTrust);
        Assert.Equal(1.50m, incidents.VerificationThreshold);
        Assert.Equal(0.00m, incidents.RejectionThreshold);
        Assert.Equal(45, incidents.ExpirationMinutes);

        var ingestion = new IngestionOptions();
        Assert.Equal(5, ingestion.CircuitBreakerFailureThreshold);
        Assert.Equal(30, ingestion.LeaseExpirySeconds);
        Assert.Equal(10, ingestion.LeaseRenewalSeconds);
    }

    [Fact]
    public void DbContextModel_ConfiguresPostGisAndIdempotencyConstraint()
    {
        var options = new DbContextOptionsBuilder<CommuteShieldDbContext>()
            .UseNpgsql("Host=localhost;Database=commuteshield_design", npgsql => npgsql.UseNetTopologySuite())
            .Options;

        using var db = new CommuteShieldDbContext(options);
        var model = db.Model;

        var arrivalEntity = model.FindEntityType(typeof(ArrivalObservation));
        Assert.NotNull(arrivalEntity);

        var idempotencyIndex = arrivalEntity!.GetIndexes()
            .FirstOrDefault(i => i.GetDatabaseName() == "ux_arrival_observations_idempotency");
        Assert.NotNull(idempotencyIndex);
        Assert.True(idempotencyIndex!.IsUnique);
        Assert.Equal(
            new[] { nameof(ArrivalObservation.Provider), nameof(ArrivalObservation.VehicleId), nameof(ArrivalObservation.StopId), nameof(ArrivalObservation.ScheduledArrivalUtc) },
            idempotencyIndex.Properties.Select(p => p.Name).ToArray());

        var stopEntity = model.FindEntityType(typeof(Stop));
        Assert.NotNull(stopEntity);
        var locationProp = stopEntity!.FindProperty(nameof(Stop.Location));
        Assert.NotNull(locationProp);
        Assert.Equal("geometry(Point, 4326)", locationProp!.GetColumnType());
    }

    [Fact]
    public async Task HealthLive_ReturnsOk_AndEchoesCorrelationId()
    {
        using var client = _factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/health/live");
        request.Headers.Add(CorrelationConstants.HeaderName, "test-corr-123");

        using var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Headers.TryGetValues(CorrelationConstants.HeaderName, out var values));
        Assert.Contains("test-corr-123", values);
    }
}
