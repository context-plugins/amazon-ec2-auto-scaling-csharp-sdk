using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record StartInstanceRefreshAnswer
{
    /// <summary>
    /// A unique ID for tracking the progress of the instance refresh.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceRefreshId")]
    public string? InstanceRefreshId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
