using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Extensions;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record LaunchTemplate
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LaunchTemplateSpecification")]
    public LaunchTemplateSpecification? LaunchTemplateSpecification { get; init; }

    /// <summary>
    /// Any properties that you specify override the same properties in the launch template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Overrides")]
    public IReadOnlyList<LaunchTemplateOverrides>? Overrides { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LaunchTemplate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LaunchTemplateSpecification.ValueEquals(other.LaunchTemplateSpecification)
            && Overrides.ValueEquals(other.Overrides)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LaunchTemplateSpecification);
        hash.AddValue(Overrides);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
