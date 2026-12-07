using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Extensions;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record BatchPutScheduledUpdateGroupActionAnswer
{
    /// <summary>
    /// The names of the scheduled actions that could not be created or updated, including an error message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailedScheduledUpdateGroupActions")]
    public IReadOnlyList<FailedScheduledUpdateGroupActionRequest>? FailedScheduledUpdateGroupActions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchPutScheduledUpdateGroupActionAnswer? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FailedScheduledUpdateGroupActions.ValueEquals(other.FailedScheduledUpdateGroupActions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FailedScheduledUpdateGroupActions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
