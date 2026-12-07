using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// The metric type. The ALBRequestCountPerTarget metric type applies only to Auto Scaling groups, Spot Fleet requests, and ECS services.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PredefinedScalingMetricType>))]
public sealed class PredefinedScalingMetricType : OpenStringEnum<PredefinedScalingMetricType>
{
    private PredefinedScalingMetricType(string value) : base(value)
    {
    }

    public static readonly PredefinedScalingMetricType AsgAverageCpuUtilization = new("ASGAverageCPUUtilization");

    public static readonly PredefinedScalingMetricType AsgAverageNetworkIn = new("ASGAverageNetworkIn");

    public static readonly PredefinedScalingMetricType AsgAverageNetworkOut = new("ASGAverageNetworkOut");

    public static readonly PredefinedScalingMetricType DynamoDbReadCapacityUtilization = new(
        "DynamoDBReadCapacityUtilization");

    public static readonly PredefinedScalingMetricType DynamoDbWriteCapacityUtilization = new(
        "DynamoDBWriteCapacityUtilization");

    public static readonly PredefinedScalingMetricType EcsServiceAverageCpuUtilization = new(
        "ECSServiceAverageCPUUtilization");

    public static readonly PredefinedScalingMetricType EcsServiceAverageMemoryUtilization = new(
        "ECSServiceAverageMemoryUtilization");

    public static readonly PredefinedScalingMetricType AlbRequestCountPerTarget = new("ALBRequestCountPerTarget");

    public static readonly PredefinedScalingMetricType RdsReaderAverageCpuUtilization = new(
        "RDSReaderAverageCPUUtilization");

    public static readonly PredefinedScalingMetricType RdsReaderAverageDatabaseConnections = new(
        "RDSReaderAverageDatabaseConnections");

    public static readonly PredefinedScalingMetricType Ec2SpotFleetRequestAverageCpuUtilization = new(
        "EC2SpotFleetRequestAverageCPUUtilization");

    public static readonly PredefinedScalingMetricType Ec2SpotFleetRequestAverageNetworkIn = new(
        "EC2SpotFleetRequestAverageNetworkIn");

    public static readonly PredefinedScalingMetricType Ec2SpotFleetRequestAverageNetworkOut = new(
        "EC2SpotFleetRequestAverageNetworkOut");

    public TResult Match<TResult>(Func<TResult> onAsgAverageCpuUtilization,
        Func<TResult> onAsgAverageNetworkIn,
        Func<TResult> onAsgAverageNetworkOut,
        Func<TResult> onDynamoDbReadCapacityUtilization,
        Func<TResult> onDynamoDbWriteCapacityUtilization,
        Func<TResult> onEcsServiceAverageCpuUtilization,
        Func<TResult> onEcsServiceAverageMemoryUtilization,
        Func<TResult> onAlbRequestCountPerTarget,
        Func<TResult> onRdsReaderAverageCpuUtilization,
        Func<TResult> onRdsReaderAverageDatabaseConnections,
        Func<TResult> onEc2SpotFleetRequestAverageCpuUtilization,
        Func<TResult> onEc2SpotFleetRequestAverageNetworkIn,
        Func<TResult> onEc2SpotFleetRequestAverageNetworkOut,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AsgAverageCpuUtilization => onAsgAverageCpuUtilization(),
            _ when this == AsgAverageNetworkIn => onAsgAverageNetworkIn(),
            _ when this == AsgAverageNetworkOut => onAsgAverageNetworkOut(),
            _ when this == DynamoDbReadCapacityUtilization => onDynamoDbReadCapacityUtilization(),
            _ when this == DynamoDbWriteCapacityUtilization => onDynamoDbWriteCapacityUtilization(),
            _ when this == EcsServiceAverageCpuUtilization => onEcsServiceAverageCpuUtilization(),
            _ when this == EcsServiceAverageMemoryUtilization => onEcsServiceAverageMemoryUtilization(),
            _ when this == AlbRequestCountPerTarget => onAlbRequestCountPerTarget(),
            _ when this == RdsReaderAverageCpuUtilization => onRdsReaderAverageCpuUtilization(),
            _ when this == RdsReaderAverageDatabaseConnections => onRdsReaderAverageDatabaseConnections(),
            _ when this == Ec2SpotFleetRequestAverageCpuUtilization => onEc2SpotFleetRequestAverageCpuUtilization(),
            _ when this == Ec2SpotFleetRequestAverageNetworkIn => onEc2SpotFleetRequestAverageNetworkIn(),
            _ when this == Ec2SpotFleetRequestAverageNetworkOut => onEc2SpotFleetRequestAverageNetworkOut(),
            _ => otherwise(Value)
        };

    public void Match(Action onAsgAverageCpuUtilization,
        Action onAsgAverageNetworkIn,
        Action onAsgAverageNetworkOut,
        Action onDynamoDbReadCapacityUtilization,
        Action onDynamoDbWriteCapacityUtilization,
        Action onEcsServiceAverageCpuUtilization,
        Action onEcsServiceAverageMemoryUtilization,
        Action onAlbRequestCountPerTarget,
        Action onRdsReaderAverageCpuUtilization,
        Action onRdsReaderAverageDatabaseConnections,
        Action onEc2SpotFleetRequestAverageCpuUtilization,
        Action onEc2SpotFleetRequestAverageNetworkIn,
        Action onEc2SpotFleetRequestAverageNetworkOut,
        Action<string> otherwise)
    {
        if (this == AsgAverageCpuUtilization) onAsgAverageCpuUtilization();
        else if (this == AsgAverageNetworkIn) onAsgAverageNetworkIn();
        else if (this == AsgAverageNetworkOut) onAsgAverageNetworkOut();
        else if (this == DynamoDbReadCapacityUtilization) onDynamoDbReadCapacityUtilization();
        else if (this == DynamoDbWriteCapacityUtilization) onDynamoDbWriteCapacityUtilization();
        else if (this == EcsServiceAverageCpuUtilization) onEcsServiceAverageCpuUtilization();
        else if (this == EcsServiceAverageMemoryUtilization) onEcsServiceAverageMemoryUtilization();
        else if (this == AlbRequestCountPerTarget) onAlbRequestCountPerTarget();
        else if (this == RdsReaderAverageCpuUtilization) onRdsReaderAverageCpuUtilization();
        else if (this == RdsReaderAverageDatabaseConnections) onRdsReaderAverageDatabaseConnections();
        else if (this == Ec2SpotFleetRequestAverageCpuUtilization) onEc2SpotFleetRequestAverageCpuUtilization();
        else if (this == Ec2SpotFleetRequestAverageNetworkIn) onEc2SpotFleetRequestAverageNetworkIn();
        else if (this == Ec2SpotFleetRequestAverageNetworkOut) onEc2SpotFleetRequestAverageNetworkOut();
        else otherwise(Value);
    }
}
