using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Extensions;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record ActionEnterStandbyRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "EnterStandby";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2011-01-01";

    /// <summary>
    /// The IDs of the instances. You can specify up to 20 instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceIds")]
    public IReadOnlyList<string>? InstanceIds { get; init; }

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
    /// Indicates whether to decrement the desired capacity of the Auto Scaling group by the number of instances moved to Standby mode.
    /// </summary>
    [JsonPropertyName("ShouldDecrementDesiredCapacity")]
    public required bool ShouldDecrementDesiredCapacity { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionEnterStandbyRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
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
        hash.AddValue(InstanceIds);
        hash.AddValue(AutoScalingGroupName);
        hash.AddValue(ShouldDecrementDesiredCapacity);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
