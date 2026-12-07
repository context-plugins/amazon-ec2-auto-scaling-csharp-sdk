using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.AutoScalingGroupApi;

/// <summary>
/// The inputs of the DeleteAutoScalingGroup operation.
/// </summary>
public sealed record DeleteAutoScalingGroupRequest
{
    public required ActionDeleteAutoScalingGroupRequest Body { get; init; }
}
