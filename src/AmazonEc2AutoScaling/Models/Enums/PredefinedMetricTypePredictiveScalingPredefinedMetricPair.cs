using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// Indicates which metrics to use. There are two different types of metrics for each metric type: one is a load metric and one is a scaling metric. For example, if the metric type is ASGCPUUtilization, the Auto Scaling group's total CPU metric is used as the load metric, and the average CPU metric is used for the scaling metric.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PredefinedMetricTypePredictiveScalingPredefinedMetricPair>))]
public sealed class PredefinedMetricTypePredictiveScalingPredefinedMetricPair : OpenStringEnum<PredefinedMetricTypePredictiveScalingPredefinedMetricPair>
{
    private PredefinedMetricTypePredictiveScalingPredefinedMetricPair(string value) : base(value)
    {
    }

    public static readonly PredefinedMetricTypePredictiveScalingPredefinedMetricPair AsgcpuUtilization = new(
        "ASGCPUUtilization");

    public static readonly PredefinedMetricTypePredictiveScalingPredefinedMetricPair AsgNetworkIn = new("ASGNetworkIn");

    public static readonly PredefinedMetricTypePredictiveScalingPredefinedMetricPair AsgNetworkOut = new(
        "ASGNetworkOut");

    public static readonly PredefinedMetricTypePredictiveScalingPredefinedMetricPair AlbRequestCount = new(
        "ALBRequestCount");

    public TResult Match<TResult>(Func<TResult> onAsgcpuUtilization,
        Func<TResult> onAsgNetworkIn,
        Func<TResult> onAsgNetworkOut,
        Func<TResult> onAlbRequestCount,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AsgcpuUtilization => onAsgcpuUtilization(),
            _ when this == AsgNetworkIn => onAsgNetworkIn(),
            _ when this == AsgNetworkOut => onAsgNetworkOut(),
            _ when this == AlbRequestCount => onAlbRequestCount(),
            _ => otherwise(Value)
        };

    public void Match(Action onAsgcpuUtilization,
        Action onAsgNetworkIn,
        Action onAsgNetworkOut,
        Action onAlbRequestCount,
        Action<string> otherwise)
    {
        if (this == AsgcpuUtilization) onAsgcpuUtilization();
        else if (this == AsgNetworkIn) onAsgNetworkIn();
        else if (this == AsgNetworkOut) onAsgNetworkOut();
        else if (this == AlbRequestCount) onAlbRequestCount();
        else otherwise(Value);
    }
}
