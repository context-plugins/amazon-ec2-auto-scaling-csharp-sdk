using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Extensions;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record BatchDeleteScheduledActionAnswer
{
    /// <summary>
    /// The names of the scheduled actions that could not be deleted, including an error message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailedScheduledActions")]
    public IReadOnlyList<FailedScheduledUpdateGroupActionRequest>? FailedScheduledActions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchDeleteScheduledActionAnswer? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FailedScheduledActions.ValueEquals(other.FailedScheduledActions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FailedScheduledActions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
