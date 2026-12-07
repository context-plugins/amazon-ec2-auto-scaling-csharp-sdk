using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// The metric type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PredefinedMetricTypePredictiveScalingPredefinedLoadMetric>))]
public sealed class PredefinedMetricTypePredictiveScalingPredefinedLoadMetric : OpenStringEnum<PredefinedMetricTypePredictiveScalingPredefinedLoadMetric>
{
    private PredefinedMetricTypePredictiveScalingPredefinedLoadMetric(string value) : base(value)
    {
    }

    public static readonly PredefinedMetricTypePredictiveScalingPredefinedLoadMetric AsgTotalCpuUtilization = new(
        "ASGTotalCPUUtilization");

    public static readonly PredefinedMetricTypePredictiveScalingPredefinedLoadMetric AsgTotalNetworkIn = new(
        "ASGTotalNetworkIn");

    public static readonly PredefinedMetricTypePredictiveScalingPredefinedLoadMetric AsgTotalNetworkOut = new(
        "ASGTotalNetworkOut");

    public static readonly PredefinedMetricTypePredictiveScalingPredefinedLoadMetric AlbTargetGroupRequestCount = new(
        "ALBTargetGroupRequestCount");

    public TResult Match<TResult>(Func<TResult> onAsgTotalCpuUtilization,
        Func<TResult> onAsgTotalNetworkIn,
        Func<TResult> onAsgTotalNetworkOut,
        Func<TResult> onAlbTargetGroupRequestCount,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AsgTotalCpuUtilization => onAsgTotalCpuUtilization(),
            _ when this == AsgTotalNetworkIn => onAsgTotalNetworkIn(),
            _ when this == AsgTotalNetworkOut => onAsgTotalNetworkOut(),
            _ when this == AlbTargetGroupRequestCount => onAlbTargetGroupRequestCount(),
            _ => otherwise(Value)
        };

    public void Match(Action onAsgTotalCpuUtilization,
        Action onAsgTotalNetworkIn,
        Action onAsgTotalNetworkOut,
        Action onAlbTargetGroupRequestCount,
        Action<string> otherwise)
    {
        if (this == AsgTotalCpuUtilization) onAsgTotalCpuUtilization();
        else if (this == AsgTotalNetworkIn) onAsgTotalNetworkIn();
        else if (this == AsgTotalNetworkOut) onAsgTotalNetworkOut();
        else if (this == AlbTargetGroupRequestCount) onAlbTargetGroupRequestCount();
        else otherwise(Value);
    }
}
