using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the PutScheduledUpdateGroupAction operation.
/// </summary>
public sealed record PutScheduledUpdateGroupActionRequest
{
    public required ActionPutScheduledUpdateGroupActionRequest Body { get; init; }
}
