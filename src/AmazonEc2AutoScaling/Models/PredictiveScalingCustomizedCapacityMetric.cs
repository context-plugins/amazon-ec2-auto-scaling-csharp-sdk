using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Extensions;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record PredictiveScalingCustomizedCapacityMetric
{
    /// <summary>
    /// One or more metric data queries to provide the data points for a capacity metric. Use multiple metric data queries only if you are performing a math expression on returned data.
    /// </summary>
    [JsonPropertyName("MetricDataQueries")]
    public required IReadOnlyList<MetricDataQuery> MetricDataQueries
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PredictiveScalingCustomizedCapacityMetric? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MetricDataQueries.ValueEquals(other.MetricDataQueries)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MetricDataQueries);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
