using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Extensions;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record CapacityReservationTarget
{
    /// <summary>
    /// The Capacity Reservation IDs to launch instances into.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationIds")]
    public IReadOnlyList<string>? CapacityReservationIds { get; init; }

    /// <summary>
    /// The resource group ARNs of the Capacity Reservation to launch instances into.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationResourceGroupArns")]
    public IReadOnlyList<string>? CapacityReservationResourceGroupArns { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CapacityReservationTarget? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CapacityReservationIds.ValueEquals(other.CapacityReservationIds)
            && CapacityReservationResourceGroupArns.ValueEquals(other.CapacityReservationResourceGroupArns)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CapacityReservationIds);
        hash.AddValue(CapacityReservationResourceGroupArns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
