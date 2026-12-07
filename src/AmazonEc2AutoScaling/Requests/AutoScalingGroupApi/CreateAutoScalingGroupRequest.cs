using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.AutoScalingGroupApi;

/// <summary>
/// The inputs of the CreateAutoScalingGroup operation.
/// </summary>
public sealed record CreateAutoScalingGroupRequest
{
    public required ActionCreateAutoScalingGroupRequest Body { get; init; }
}
