using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the DescribeMetricCollectionTypes operation.
/// </summary>
public sealed record DescribeMetricCollectionTypesRequest
{
    public required ActionDescribeMetricCollectionTypesRequest Body { get; init; }
}
