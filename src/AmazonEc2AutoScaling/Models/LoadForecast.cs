using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Extensions;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record LoadForecast
{
    /// <summary>
    /// The timestamps for the data points, in UTC format.
    /// </summary>
    [JsonPropertyName("Timestamps")]
    public required IReadOnlyList<DateTimeOffset> Timestamps
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The values of the data points.
    /// </summary>
    [JsonPropertyName("Values")]
    public required IReadOnlyList<double> Values
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("MetricSpecification")]
    public required PredictiveScalingMetricSpecification MetricSpecification
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LoadForecast? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Timestamps.ValueEquals(other.Timestamps)
            && Values.ValueEquals(other.Values)
            && MetricSpecification.ValueEquals(other.MetricSpecification)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Timestamps);
        hash.AddValue(Values);
        hash.AddValue(MetricSpecification);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
