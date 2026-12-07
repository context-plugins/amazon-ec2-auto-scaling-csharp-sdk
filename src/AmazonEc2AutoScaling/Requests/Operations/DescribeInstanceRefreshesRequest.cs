using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the DescribeInstanceRefreshes operation.
/// </summary>
public sealed record DescribeInstanceRefreshesRequest
{
    public required ActionDescribeInstanceRefreshesRequest Body { get; init; }
}
