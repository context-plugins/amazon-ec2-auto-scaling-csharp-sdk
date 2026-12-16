using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record ActionSetDesiredCapacityRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "SetDesiredCapacity";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2011-01-01";

    /// <summary>
    /// The name of the Auto Scaling group.
    /// </summary>
    [JsonPropertyName("AutoScalingGroupName")]
    public required string AutoScalingGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The desired capacity is the initial capacity of the Auto Scaling group after this operation completes and the capacity it attempts to maintain.
    /// </summary>
    [JsonPropertyName("DesiredCapacity")]
    public required int DesiredCapacity { get; init; }

    /// <summary>
    /// Indicates whether Amazon EC2 Auto Scaling waits for the cooldown period to complete before initiating a scaling activity to set your Auto Scaling group to its new capacity. By default, Amazon EC2 Auto Scaling does not honor the cooldown period during manual scaling activities.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HonorCooldown")]
    public bool? HonorCooldown { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
