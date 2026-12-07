using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the ResumeProcesses operation.
/// </summary>
public sealed record ResumeProcessesRequest
{
    public required ActionResumeProcessesRequest Body { get; init; }
}
