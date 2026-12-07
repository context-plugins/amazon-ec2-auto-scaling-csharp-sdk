using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.TrafficSource;

/// <summary>
/// The inputs of the AttachTrafficSources operation.
/// </summary>
public sealed record AttachTrafficSourcesRequest
{
    public required ActionAttachTrafficSourcesRequest Body { get; init; }
}
