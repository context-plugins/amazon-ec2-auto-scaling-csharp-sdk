using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.ScheduledAction;

/// <summary>
/// The inputs of the DeleteScheduledAction operation.
/// </summary>
public sealed record DeleteScheduledActionRequest
{
    public required ActionDeleteScheduledActionRequest Body { get; init; }
}
