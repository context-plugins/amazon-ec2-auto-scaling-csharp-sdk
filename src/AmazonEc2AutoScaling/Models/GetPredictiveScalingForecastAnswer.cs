using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Extensions;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record GetPredictiveScalingForecastAnswer
{
    /// <summary>
    /// The load forecast.
    /// </summary>
    [JsonPropertyName("LoadForecast")]
    public required IReadOnlyList<LoadForecast> LoadForecast
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("CapacityForecast")]
    public required CapacityForecast CapacityForecast
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time the forecast was made.
    /// </summary>
    [JsonPropertyName("UpdateTime")]
    public required DateTimeOffset UpdateTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetPredictiveScalingForecastAnswer? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LoadForecast.ValueEquals(other.LoadForecast)
            && CapacityForecast.ValueEquals(other.CapacityForecast)
            && UpdateTime.ValueEquals(other.UpdateTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LoadForecast);
        hash.AddValue(CapacityForecast);
        hash.AddValue(UpdateTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
