using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the SetDesiredCapacity operation.
/// </summary>
public sealed record SetDesiredCapacityRequest
{
    public required ActionSetDesiredCapacityRequest Body { get; init; }
}
