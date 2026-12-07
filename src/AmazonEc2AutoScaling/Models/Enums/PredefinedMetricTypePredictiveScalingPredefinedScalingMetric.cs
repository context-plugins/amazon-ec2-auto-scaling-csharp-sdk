using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// The metric type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PredefinedMetricTypePredictiveScalingPredefinedScalingMetric>))]
public sealed class PredefinedMetricTypePredictiveScalingPredefinedScalingMetric : OpenStringEnum<PredefinedMetricTypePredictiveScalingPredefinedScalingMetric>
{
    private PredefinedMetricTypePredictiveScalingPredefinedScalingMetric(string value) : base(value)
    {
    }

    public static readonly PredefinedMetricTypePredictiveScalingPredefinedScalingMetric AsgAverageCpuUtilization = new(
        "ASGAverageCPUUtilization");

    public static readonly PredefinedMetricTypePredictiveScalingPredefinedScalingMetric AsgAverageNetworkIn = new(
        "ASGAverageNetworkIn");

    public static readonly PredefinedMetricTypePredictiveScalingPredefinedScalingMetric AsgAverageNetworkOut = new(
        "ASGAverageNetworkOut");

    public static readonly PredefinedMetricTypePredictiveScalingPredefinedScalingMetric AlbRequestCountPerTarget = new(
        "ALBRequestCountPerTarget");

    public TResult Match<TResult>(Func<TResult> onAsgAverageCpuUtilization,
        Func<TResult> onAsgAverageNetworkIn,
        Func<TResult> onAsgAverageNetworkOut,
        Func<TResult> onAlbRequestCountPerTarget,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AsgAverageCpuUtilization => onAsgAverageCpuUtilization(),
            _ when this == AsgAverageNetworkIn => onAsgAverageNetworkIn(),
            _ when this == AsgAverageNetworkOut => onAsgAverageNetworkOut(),
            _ when this == AlbRequestCountPerTarget => onAlbRequestCountPerTarget(),
            _ => otherwise(Value)
        };

    public void Match(Action onAsgAverageCpuUtilization,
        Action onAsgAverageNetworkIn,
        Action onAsgAverageNetworkOut,
        Action onAlbRequestCountPerTarget,
        Action<string> otherwise)
    {
        if (this == AsgAverageCpuUtilization) onAsgAverageCpuUtilization();
        else if (this == AsgAverageNetworkIn) onAsgAverageNetworkIn();
        else if (this == AsgAverageNetworkOut) onAsgAverageNetworkOut();
        else if (this == AlbRequestCountPerTarget) onAlbRequestCountPerTarget();
        else otherwise(Value);
    }
}
