using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.Operations;

/// <summary>
/// The inputs of the PutAccountSetting operation.
/// </summary>
public sealed record PutAccountSettingRequest
{
    public required ActionPutAccountSettingRequest Body { get; init; }
}
