using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.ScheduledAction;

/// <summary>
/// The inputs of the DescribeScheduledActions operation.
/// </summary>
public sealed record DescribeScheduledActionsRequest
{
    public required ActionDescribeScheduledActionsRequest Body { get; init; }
}
