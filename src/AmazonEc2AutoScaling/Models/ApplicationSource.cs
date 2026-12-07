using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Extensions;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record ApplicationSource
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of a AWS CloudFormation stack.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudFormationStackARN")]
    public string? CloudFormationStackArn { get; init; }

    /// <summary>
    /// A set of tags (up to 50).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagFilters")]
    public IReadOnlyList<TagFilter>? TagFilters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApplicationSource? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CloudFormationStackArn.ValueEquals(other.CloudFormationStackArn)
            && TagFilters.ValueEquals(other.TagFilters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CloudFormationStackArn);
        hash.AddValue(TagFilters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
