using AmazonEc2AutoScaling.Models.Enums;

namespace AmazonEc2AutoScaling.Requests.ScalingPlanApi;

/// <summary>
/// The inputs of the CreateScalingPlan operation.
/// </summary>
public sealed record CreateScalingPlanOperationRequest
{
    public required XAmzTargetAutoScalingScalingPlanApi XAmzTarget { get; init; }
}
