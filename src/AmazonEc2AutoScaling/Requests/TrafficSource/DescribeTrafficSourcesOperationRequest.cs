using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.TrafficSource;

/// <summary>
/// The inputs of the DescribeTrafficSources operation.
/// </summary>
public sealed record DescribeTrafficSourcesOperationRequest
{
    public required ActionDescribeTrafficSourcesRequest Body { get; init; }
}
