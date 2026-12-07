using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record RollbackDetails
{
    /// <summary>
    /// The reason for this instance refresh rollback (for example, whether a manual or automatic rollback was initiated).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RollbackReason")]
    public string? RollbackReason { get; init; }

    /// <summary>
    /// The date and time at which the rollback began.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RollbackStartTime")]
    public DateTimeOffset? RollbackStartTime { get; init; }

    /// <summary>
    /// Indicates the value of PercentageComplete at the time the rollback started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PercentageCompleteOnRollback")]
    public int? PercentageCompleteOnRollback { get; init; }

    /// <summary>
    /// Indicates the value of InstancesToUpdate at the time the rollback started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstancesToUpdateOnRollback")]
    public int? InstancesToUpdateOnRollback { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProgressDetailsOnRollback")]
    public InstanceRefreshProgressDetails? ProgressDetailsOnRollback { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
