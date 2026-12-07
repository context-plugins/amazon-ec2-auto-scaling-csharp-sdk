using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the EnableMetricsCollection operation.
/// </summary>
public sealed record EnableMetricsCollectionRequest
{
    public required ActionEnableMetricsCollectionRequest Body { get; init; }
}
