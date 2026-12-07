using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the DescribeScalingProcessTypes operation.
/// </summary>
public sealed record DescribeScalingProcessTypesRequest
{
    public required ActionDescribeScalingProcessTypesRequest Body { get; init; }
}
