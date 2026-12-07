using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record ActionDeleteLaunchConfigurationRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DeleteLaunchConfiguration";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2011-01-01";

    /// <summary>
    /// The name of the launch configuration.
    /// </summary>
    [JsonPropertyName("LaunchConfigurationName")]
    public required string LaunchConfigurationName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
