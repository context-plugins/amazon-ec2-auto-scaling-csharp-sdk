using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the DisableMetricsCollection operation.
/// </summary>
public sealed record DisableMetricsCollectionRequest
{
    public required ActionDisableMetricsCollectionRequest Body { get; init; }
}
