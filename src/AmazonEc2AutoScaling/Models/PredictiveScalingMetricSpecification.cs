using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Models;

public record PredictiveScalingMetricSpecification
{
    /// <summary>
    /// Specifies the target utilization. Some metrics are based on a count instead of a percentage, such as the request count for an Application Load Balancer or the number of messages in an SQS queue. If the scaling policy specifies one of these metrics, specify the target utilization as the optimal average request or message count per instance during any one-minute interval.
    /// </summary>
    [JsonPropertyName("TargetValue")]
    public required double TargetValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PredefinedMetricPairSpecification")]
    public PredictiveScalingPredefinedMetricPair? PredefinedMetricPairSpecification { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PredefinedScalingMetricSpecification")]
    public PredictiveScalingPredefinedScalingMetric? PredefinedScalingMetricSpecification { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PredefinedLoadMetricSpecification")]
    public PredictiveScalingPredefinedLoadMetric? PredefinedLoadMetricSpecification { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomizedScalingMetricSpecification")]
    public PredictiveScalingCustomizedScalingMetric? CustomizedScalingMetricSpecification { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomizedLoadMetricSpecification")]
    public PredictiveScalingCustomizedLoadMetric? CustomizedLoadMetricSpecification { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomizedCapacityMetricSpecification")]
    public PredictiveScalingCustomizedCapacityMetric? CustomizedCapacityMetricSpecification { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
