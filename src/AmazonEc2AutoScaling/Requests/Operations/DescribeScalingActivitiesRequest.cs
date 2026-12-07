using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the DescribeScalingActivities operation.
/// </summary>
public sealed record DescribeScalingActivitiesRequest
{
    public required ActionDescribeScalingActivitiesRequest Body { get; init; }
}
