using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.LaunchConfigurationApi;

/// <summary>
/// The inputs of the DeleteLaunchConfiguration operation.
/// </summary>
public sealed record DeleteLaunchConfigurationRequest
{
    public required ActionDeleteLaunchConfigurationRequest Body { get; init; }
}
