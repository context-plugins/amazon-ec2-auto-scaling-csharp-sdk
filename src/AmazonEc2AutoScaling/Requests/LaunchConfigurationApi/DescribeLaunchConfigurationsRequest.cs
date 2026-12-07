using AmazonEc2AutoScaling.Models;

namespace AmazonEc2AutoScaling.Requests.LaunchConfigurationApi;

/// <summary>
/// The inputs of the DescribeLaunchConfigurations operation.
/// </summary>
public sealed record DescribeLaunchConfigurationsRequest
{
    public required ActionDescribeLaunchConfigurationsRequest Body { get; init; }
}
