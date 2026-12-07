using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the LaunchInstances operation.
/// </summary>
public sealed record LaunchInstancesOperationRequest
{
    public required ActionLaunchInstancesRequest Body { get; init; }
}
