using AmazonEc2AutoScaling.Models.Enums;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the DescribeScalingPlanResources operation.
/// </summary>
public sealed record DescribeScalingPlanResourcesOperationRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
