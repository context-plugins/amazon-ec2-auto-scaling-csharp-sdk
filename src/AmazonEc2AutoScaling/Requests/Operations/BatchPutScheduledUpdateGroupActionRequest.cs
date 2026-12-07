using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the BatchPutScheduledUpdateGroupAction operation.
/// </summary>
public sealed record BatchPutScheduledUpdateGroupActionRequest
{
    public required ActionBatchPutScheduledUpdateGroupActionRequest Body { get; init; }
}
