using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Extensions;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record ActionBatchDeleteScheduledActionRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "BatchDeleteScheduledAction";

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
    /// The names of the scheduled actions to delete. The maximum number allowed is 50.
    /// </summary>
    [JsonPropertyName("ScheduledActionNames")]
    public required IReadOnlyList<string> ScheduledActionNames
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionBatchDeleteScheduledActionRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && AutoScalingGroupName.ValueEquals(other.AutoScalingGroupName)
            && ScheduledActionNames.ValueEquals(other.ScheduledActionNames)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(AutoScalingGroupName);
        hash.AddValue(ScheduledActionNames);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
