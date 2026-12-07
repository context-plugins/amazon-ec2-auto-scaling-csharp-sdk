using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Extensions;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record GetScalingPlanResourceForecastDataResponse
{
    /// <summary>
    /// The data points to return.
    /// </summary>
    [JsonPropertyName("Datapoints")]
    public required IReadOnlyList<Datapoint> Datapoints
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetScalingPlanResourceForecastDataResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Datapoints.ValueEquals(other.Datapoints)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Datapoints);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
