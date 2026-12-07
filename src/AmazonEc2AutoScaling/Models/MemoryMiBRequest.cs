using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record MemoryMiBRequest
{
    /// <summary>
    /// The memory minimum in MiB.
    /// </summary>
    [JsonPropertyName("Min")]
    public required int Min { get; init; }

    /// <summary>
    /// The memory maximum in MiB.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Max")]
    public int? Max { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
