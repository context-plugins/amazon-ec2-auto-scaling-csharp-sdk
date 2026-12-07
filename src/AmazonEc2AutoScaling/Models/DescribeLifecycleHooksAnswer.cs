using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Extensions;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record DescribeLifecycleHooksAnswer
{
    /// <summary>
    /// The lifecycle hooks for the specified group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LifecycleHooks")]
    public IReadOnlyList<LifecycleHook>? LifecycleHooks { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeLifecycleHooksAnswer? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LifecycleHooks.ValueEquals(other.LifecycleHooks)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LifecycleHooks);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
