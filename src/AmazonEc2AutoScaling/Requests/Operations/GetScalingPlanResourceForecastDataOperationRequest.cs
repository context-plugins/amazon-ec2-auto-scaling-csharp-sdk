using AmazonEc2AutoScaling.Models.Enums;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the GetScalingPlanResourceForecastData operation.
/// </summary>
public sealed record GetScalingPlanResourceForecastDataOperationRequest
{
    public required XAmzTargetGetScalingPlanResourceForecastData XAmzTarget { get; init; }
}
