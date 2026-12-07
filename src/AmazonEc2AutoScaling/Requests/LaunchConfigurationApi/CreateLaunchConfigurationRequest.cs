using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.LaunchConfigurationApi;

/// <summary>
/// The inputs of the CreateLaunchConfiguration operation.
/// </summary>
public sealed record CreateLaunchConfigurationRequest
{
    public required ActionCreateLaunchConfigurationRequest Body { get; init; }
}
