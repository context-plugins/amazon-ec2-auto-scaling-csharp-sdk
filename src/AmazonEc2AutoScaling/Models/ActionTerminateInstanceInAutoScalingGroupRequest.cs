using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Extensions;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record ActionTerminateInstanceInAutoScalingGroupRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "TerminateInstanceInAutoScalingGroup";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2011-01-01";

    /// <summary>
    /// The ID of the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceId")]
    public string? InstanceId { get; init; }

    /// <summary>
    /// The IDs of the instances. You can specify up to 100 instances. This parameter requires that you also specify AutoScalingGroupName.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceIds")]
    public IReadOnlyList<string>? InstanceIds { get; init; }

    /// <summary>
    /// The name of the Auto Scaling group. Required when using InstanceIds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoScalingGroupName")]
    public string? AutoScalingGroupName { get; init; }

    /// <summary>
    /// Indicates whether terminating the instance also decrements the size of the Auto Scaling group.
    /// </summary>
    [JsonPropertyName("ShouldDecrementDesiredCapacity")]
    public required bool ShouldDecrementDesiredCapacity { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionTerminateInstanceInAutoScalingGroupRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && InstanceId.ValueEquals(other.InstanceId)
            && InstanceIds.ValueEquals(other.InstanceIds)
            && AutoScalingGroupName.ValueEquals(other.AutoScalingGroupName)
            && ShouldDecrementDesiredCapacity.ValueEquals(other.ShouldDecrementDesiredCapacity)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(InstanceId);
        hash.AddValue(InstanceIds);
        hash.AddValue(AutoScalingGroupName);
        hash.AddValue(ShouldDecrementDesiredCapacity);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
