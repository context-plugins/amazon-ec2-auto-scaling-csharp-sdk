using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the SuspendProcesses operation.
/// </summary>
public sealed record SuspendProcessesRequest
{
    public required ActionSuspendProcessesRequest Body { get; init; }
}
