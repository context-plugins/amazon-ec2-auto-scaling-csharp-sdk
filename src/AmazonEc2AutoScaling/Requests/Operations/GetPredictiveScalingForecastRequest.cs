using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the GetPredictiveScalingForecast operation.
/// </summary>
public sealed record GetPredictiveScalingForecastRequest
{
    public required ActionGetPredictiveScalingForecastRequest Body { get; init; }
}
