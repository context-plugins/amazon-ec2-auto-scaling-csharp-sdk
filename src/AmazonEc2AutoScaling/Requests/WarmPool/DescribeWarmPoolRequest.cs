using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.WarmPool;

/// <summary>
/// The inputs of the DescribeWarmPool operation.
/// </summary>
public sealed record DescribeWarmPoolRequest
{
    public required ActionDescribeWarmPoolRequest Body { get; init; }
}
