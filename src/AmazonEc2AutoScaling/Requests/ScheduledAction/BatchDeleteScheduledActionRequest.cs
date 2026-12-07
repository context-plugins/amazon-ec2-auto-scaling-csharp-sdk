using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.ScheduledAction;

/// <summary>
/// The inputs of the BatchDeleteScheduledAction operation.
/// </summary>
public sealed record BatchDeleteScheduledActionRequest
{
    public required ActionBatchDeleteScheduledActionRequest Body { get; init; }
}
