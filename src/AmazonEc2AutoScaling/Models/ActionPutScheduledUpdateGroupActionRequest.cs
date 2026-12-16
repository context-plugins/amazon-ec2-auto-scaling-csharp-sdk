using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record ActionPutScheduledUpdateGroupActionRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "PutScheduledUpdateGroupAction";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2011-01-01";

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
    /// The name of this scaling action.
    /// </summary>
    [JsonPropertyName("ScheduledActionName")]
    public required string ScheduledActionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// This property is no longer used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Time")]
    public DateTimeOffset? Time { get; init; }

    /// <summary>
    /// The date and time for this action to start, in YYYY-MM-DDThh:mm:ssZ format in UTC/GMT only and in quotes (for example, "2021-06-01T00:00:00Z"). If you specify Recurrence and StartTime, Amazon EC2 Auto Scaling performs the action at this time, and then performs the action based on the specified recurrence.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The date and time for the recurring schedule to end, in UTC. For example, "2021-06-01T00:00:00Z".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndTime")]
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>
    /// The recurring schedule for this action. This format consists of five fields separated by white spaces: [Minute] [Hour] [Day_of_Month] [Month_of_Year] [Day_of_Week]. The value must be in quotes (for example, "30 0 1 1,6,12 *"). For more information about this format, see Crontab. When StartTime and EndTime are specified with Recurrence, they form the boundaries of when the recurring action starts and stops. Cron expressions use Universal Coordinated Time (UTC) by default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Recurrence")]
    public string? Recurrence { get; init; }

    /// <summary>
    /// The minimum size of the Auto Scaling group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinSize")]
    public int? MinSize { get; init; }

    /// <summary>
    /// The maximum size of the Auto Scaling group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxSize")]
    public int? MaxSize { get; init; }

    /// <summary>
    /// The desired capacity is the initial capacity of the Auto Scaling group after the scheduled action runs and the capacity it attempts to maintain. It can scale beyond this capacity if you add more scaling conditions. You must specify at least one of the following properties: MaxSize, MinSize, or DesiredCapacity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DesiredCapacity")]
    public int? DesiredCapacity { get; init; }

    /// <summary>
    /// Specifies the time zone for a cron expression. If a time zone is not provided, UTC is used by default. Valid values are the canonical names of the IANA time zones, derived from the IANA Time Zone Database (such as Etc/GMT+9 or Pacific/Tahiti). For more information, see https://en.wikipedia.org/wiki/List_of_tz_database_time_zones.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeZone")]
    public string? TimeZone { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
