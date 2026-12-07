using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Extensions;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record DetachInstancesQuery
{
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
    /// Indicates whether the Auto Scaling group decrements the desired capacity value by the number of instances detached.
    /// </summary>
    [JsonPropertyName("ShouldDecrementDesiredCapacity")]
    public required bool ShouldDecrementDesiredCapacity { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DetachInstancesQuery? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InstanceIds.ValueEquals(other.InstanceIds)
            && AutoScalingGroupName.ValueEquals(other.AutoScalingGroupName)
            && ShouldDecrementDesiredCapacity.ValueEquals(other.ShouldDecrementDesiredCapacity)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InstanceIds);
        hash.AddValue(AutoScalingGroupName);
        hash.AddValue(ShouldDecrementDesiredCapacity);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
