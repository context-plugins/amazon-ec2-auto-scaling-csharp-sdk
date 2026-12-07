using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record InstanceReusePolicy
{
    /// <summary>
    /// Specifies whether instances in the Auto Scaling group can be returned to the warm pool on scale in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReuseOnScaleIn")]
    public bool? ReuseOnScaleIn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
