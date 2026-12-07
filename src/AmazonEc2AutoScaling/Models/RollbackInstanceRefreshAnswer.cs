using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record RollbackInstanceRefreshAnswer
{
    /// <summary>
    /// The instance refresh ID associated with the request. This is the unique ID assigned to the instance refresh when it was started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceRefreshId")]
    public string? InstanceRefreshId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
