using AmazonEc2AutoScaling.Models.Enums;

namespace AmazonEc2AutoScaling.Requests.ScalingPlanApi;

/// <summary>
/// The inputs of the DescribeScalingPlans operation.
/// </summary>
public sealed record DescribeScalingPlansOperationRequest
{
    public required XAmzTargetDescribeScalingPlans XAmzTarget { get; init; }
}
