using AmazonEc2AutoScaling.Models.Enums;

namespace AmazonEc2AutoScaling.Requests.ScalingPlanApi;

/// <summary>
/// The inputs of the UpdateScalingPlan operation.
/// </summary>
public sealed record UpdateScalingPlanOperationRequest
{
    public required XAmzTargetUpdateScalingPlan XAmzTarget { get; init; }
}
