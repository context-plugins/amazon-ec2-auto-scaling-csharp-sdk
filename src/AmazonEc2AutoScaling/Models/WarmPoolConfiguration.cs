using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Models;
using AmazonEc2AutoScaling.Models.Enums;

namespace AmazonEc2AutoScaling.Models;

public record WarmPoolConfiguration
{
    /// <summary>
    /// The maximum number of instances that are allowed to be in the warm pool or in any state except Terminated for the Auto Scaling group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxGroupPreparedCapacity")]
    public int? MaxGroupPreparedCapacity { get; init; }

    /// <summary>
    /// The minimum number of instances to maintain in the warm pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinSize")]
    public int? MinSize { get; init; }

    /// <summary>
    /// The instance state to transition to after the lifecycle actions are complete.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PoolState")]
    public PoolState? PoolState { get; init; }

    /// <summary>
    /// The status of a warm pool that is marked for deletion.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public Status? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceReusePolicy")]
    public InstanceReusePolicy? InstanceReusePolicy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
