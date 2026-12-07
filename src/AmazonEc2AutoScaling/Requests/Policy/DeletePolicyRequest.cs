using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Policy;

/// <summary>
/// The inputs of the DeletePolicy operation.
/// </summary>
public sealed record DeletePolicyRequest
{
    public required ActionDeletePolicyRequest Body { get; init; }
}
