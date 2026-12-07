using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.AutoScalingGroupApi;

/// <summary>
/// The inputs of the UpdateAutoScalingGroup operation.
/// </summary>
public sealed record UpdateAutoScalingGroupRequest
{
    public required ActionUpdateAutoScalingGroupRequest Body { get; init; }
}
