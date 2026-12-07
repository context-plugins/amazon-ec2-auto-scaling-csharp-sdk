using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// The metric type. The following predefined metrics are available: ASGAverageCPUUtilization - Average CPU utilization of the Auto Scaling group. ASGAverageNetworkIn - Average number of bytes received on all network interfaces by the Auto Scaling group. ASGAverageNetworkOut - Average number of bytes sent out on all network interfaces by the Auto Scaling group. ALBRequestCountPerTarget - Average Application Load Balancer request count per target for your Auto Scaling group.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PredefinedMetricTypePredefinedMetricSpecification>))]
public sealed class PredefinedMetricTypePredefinedMetricSpecification : OpenStringEnum<PredefinedMetricTypePredefinedMetricSpecification>
{
    private PredefinedMetricTypePredefinedMetricSpecification(string value) : base(value)
    {
    }

    public static readonly PredefinedMetricTypePredefinedMetricSpecification AsgAverageCpuUtilization = new(
        "ASGAverageCPUUtilization");

    public static readonly PredefinedMetricTypePredefinedMetricSpecification AsgAverageNetworkIn = new(
        "ASGAverageNetworkIn");

    public static readonly PredefinedMetricTypePredefinedMetricSpecification AsgAverageNetworkOut = new(
        "ASGAverageNetworkOut");

    public static readonly PredefinedMetricTypePredefinedMetricSpecification AlbRequestCountPerTarget = new(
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
