using System.Text.Json.Serialization;

namespace CommuteShield.Application.Common;

public static class CorrelationConstants
{
    public const string HeaderName = "X-Correlation-ID";
}

public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalCount);

/// <summary>
/// Fixed SPEC.md §3.1 provenance contract for live and analytical responses.
/// </summary>
public sealed record ProvenanceMetadata(
    [property: JsonPropertyName("dataSource")] string DataSource,
    [property: JsonPropertyName("dataAgeSeconds")] int DataAgeSeconds,
    [property: JsonPropertyName("computedAt")] DateTimeOffset ComputedAt,
    [property: JsonPropertyName("sampleSize")] int? SampleSize = null,
    [property: JsonPropertyName("pollingUncertaintySeconds")] int? PollingUncertaintySeconds = null);
