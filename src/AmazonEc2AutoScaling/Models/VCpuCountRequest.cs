using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record VCpuCountRequest
{
    /// <summary>
    /// The minimum number of vCPUs.
    /// </summary>
    [JsonPropertyName("Min")]
    public required int Min { get; init; }

    /// <summary>
    /// The maximum number of vCPUs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Max")]
    public int? Max { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
