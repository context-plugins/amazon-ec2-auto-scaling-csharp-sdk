using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the TerminateInstanceInAutoScalingGroup operation.
/// </summary>
public sealed record TerminateInstanceInAutoScalingGroupRequest
{
    public required ActionTerminateInstanceInAutoScalingGroupRequest Body { get; init; }
}
