using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the CreateOrUpdateTags operation.
/// </summary>
public sealed record CreateOrUpdateTagsRequest
{
    public required ActionCreateOrUpdateTagsRequest Body { get; init; }
}
