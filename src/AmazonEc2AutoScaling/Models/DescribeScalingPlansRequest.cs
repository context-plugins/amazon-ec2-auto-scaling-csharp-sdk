using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Extensions;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record DescribeScalingPlansRequest
{
    /// <summary>
    /// The names of the scaling plans (up to 10). If you specify application sources, you cannot specify scaling plan names.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScalingPlanNames")]
    public IReadOnlyList<string>? ScalingPlanNames { get; init; }

    /// <summary>
    /// The version number of the scaling plan. Currently, the only valid value is 1. If you specify a scaling plan version, you must also specify a scaling plan name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScalingPlanVersion")]
    public int? ScalingPlanVersion { get; init; }

    /// <summary>
    /// The sources for the applications (up to 10). If you specify scaling plan names, you cannot specify application sources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationSources")]
    public IReadOnlyList<ApplicationSource>? ApplicationSources { get; init; }

    /// <summary>
    /// The maximum number of scalable resources to return. This value can be between 1 and 50. The default value is 50.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxResults")]
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeScalingPlansRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ScalingPlanNames.ValueEquals(other.ScalingPlanNames)
            && ScalingPlanVersion.ValueEquals(other.ScalingPlanVersion)
            && ApplicationSources.ValueEquals(other.ApplicationSources)
            && MaxResults.ValueEquals(other.MaxResults)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ScalingPlanNames);
        hash.AddValue(ScalingPlanVersion);
        hash.AddValue(ApplicationSources);
        hash.AddValue(MaxResults);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
