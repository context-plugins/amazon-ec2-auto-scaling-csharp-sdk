using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the DescribeAccountLimits operation.
/// </summary>
public sealed record DescribeAccountLimitsRequest
{
    public required ActionDescribeAccountLimitsRequest Body { get; init; }
}
