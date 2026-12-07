using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the DeleteTags operation.
/// </summary>
public sealed record DeleteTagsRequest
{
    public required ActionDeleteTagsRequest Body { get; init; }
}
