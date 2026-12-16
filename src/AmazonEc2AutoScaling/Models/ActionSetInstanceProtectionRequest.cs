using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Extensions;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record ActionSetInstanceProtectionRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "SetInstanceProtection";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2011-01-01";

    /// <summary>
    /// One or more instance IDs. You can specify up to 50 instances.
    /// </summary>
    [JsonPropertyName("InstanceIds")]
    public required IReadOnlyList<string> InstanceIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the Auto Scaling group.
    /// </summary>
    [JsonPropertyName("AutoScalingGroupName")]
    public required string AutoScalingGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates whether the instance is protected from termination by Amazon EC2 Auto Scaling when scaling in.
    /// </summary>
    [JsonPropertyName("ProtectedFromScaleIn")]
    public required bool ProtectedFromScaleIn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionSetInstanceProtectionRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && InstanceIds.ValueEquals(other.InstanceIds)
            && AutoScalingGroupName.ValueEquals(other.AutoScalingGroupName)
            && ProtectedFromScaleIn.ValueEquals(other.ProtectedFromScaleIn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(InstanceIds);
        hash.AddValue(AutoScalingGroupName);
        hash.AddValue(ProtectedFromScaleIn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
