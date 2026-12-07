using AmazonEc2AutoScaling.Models.Enums;

namespace AmazonEc2AutoScaling.Requests.ScalingPlanApi;

/// <summary>
/// The inputs of the DeleteScalingPlan operation.
/// </summary>
public sealed record DeleteScalingPlanOperationRequest
{
    public required XAmzTargetDeleteScalingPlan XAmzTarget { get; init; }
}
