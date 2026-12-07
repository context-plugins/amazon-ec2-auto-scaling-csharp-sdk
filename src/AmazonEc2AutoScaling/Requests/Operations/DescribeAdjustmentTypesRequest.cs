using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the DescribeAdjustmentTypes operation.
/// </summary>
public sealed record DescribeAdjustmentTypesRequest
{
    public required ActionDescribeAdjustmentTypesRequest Body { get; init; }
}
