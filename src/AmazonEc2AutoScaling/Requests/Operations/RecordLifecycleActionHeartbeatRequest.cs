using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the RecordLifecycleActionHeartbeat operation.
/// </summary>
public sealed record RecordLifecycleActionHeartbeatRequest
{
    public required ActionRecordLifecycleActionHeartbeatRequest Body { get; init; }
}
