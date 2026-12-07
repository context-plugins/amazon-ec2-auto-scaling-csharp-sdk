using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Extensions;
using AmazonEc2AutoScaling.Core.Models;
using AmazonEc2AutoScaling.Models.Enums;

namespace AmazonEc2AutoScaling.Models;

public record CustomizedLoadMetricSpecification
{
    /// <summary>
    /// The name of the metric.
    /// </summary>
    [JsonPropertyName("MetricName")]
    public required string MetricName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The namespace of the metric.
    /// </summary>
    [JsonPropertyName("Namespace")]
    public required string Namespace
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The dimensions of the metric. Conditional: If you published your metric with dimensions, you must specify the same dimensions in your customized load metric specification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Dimensions")]
    public IReadOnlyList<MetricDimension>? Dimensions { get; init; }

    /// <summary>
    /// The statistic of the metric. The only valid value is Sum.
    /// </summary>
    [JsonPropertyName("Statistic")]
    public required StatisticCustomizedLoadMetricSpecification Statistic
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unit of the metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Unit")]
    public string? Unit { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CustomizedLoadMetricSpecification? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MetricName.ValueEquals(other.MetricName)
            && Namespace.ValueEquals(other.Namespace)
            && Dimensions.ValueEquals(other.Dimensions)
            && Statistic.ValueEquals(other.Statistic)
            && Unit.ValueEquals(other.Unit)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MetricName);
        hash.AddValue(Namespace);
        hash.AddValue(Dimensions);
        hash.AddValue(Statistic);
        hash.AddValue(Unit);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
