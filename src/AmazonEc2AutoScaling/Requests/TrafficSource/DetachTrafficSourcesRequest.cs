using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.TrafficSource;

/// <summary>
/// The inputs of the DetachTrafficSources operation.
/// </summary>
public sealed record DetachTrafficSourcesRequest
{
    public required ActionDetachTrafficSourcesRequest Body { get; init; }
}
