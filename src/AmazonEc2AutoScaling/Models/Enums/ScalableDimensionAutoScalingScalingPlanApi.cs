using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// The scalable dimension associated with the resource. autoscaling:autoScalingGroup:DesiredCapacity - The desired capacity of an Auto Scaling group. ecs:service:DesiredCount - The desired task count of an ECS service. ec2:spot-fleet-request:TargetCapacity - The target capacity of a Spot Fleet request. dynamodb:table:ReadCapacityUnits - The provisioned read capacity for a DynamoDB table. dynamodb:table:WriteCapacityUnits - The provisioned write capacity for a DynamoDB table. dynamodb:index:ReadCapacityUnits - The provisioned read capacity for a DynamoDB global secondary index. dynamodb:index:Writ
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScalableDimensionAutoScalingScalingPlanApi>))]
public sealed class ScalableDimensionAutoScalingScalingPlanApi : OpenStringEnum<ScalableDimensionAutoScalingScalingPlanApi>
{
    private ScalableDimensionAutoScalingScalingPlanApi(string value) : base(value)
    {
    }

    public static readonly ScalableDimensionAutoScalingScalingPlanApi AutoscalingAutoScalingGroupDesiredCapacity = new(
        "autoscaling:autoScalingGroup:DesiredCapacity");

    public static readonly ScalableDimensionAutoScalingScalingPlanApi EcsServiceDesiredCount = new(
        "ecs:service:DesiredCount");

    public static readonly ScalableDimensionAutoScalingScalingPlanApi Ec2SpotFleetRequestTargetCapacity = new(
        "ec2:spot-fleet-request:TargetCapacity");

    public static readonly ScalableDimensionAutoScalingScalingPlanApi RdsClusterReadReplicaCount = new(
        "rds:cluster:ReadReplicaCount");

    public static readonly ScalableDimensionAutoScalingScalingPlanApi DynamodbTableReadCapacityUnits = new(
        "dynamodb:table:ReadCapacityUnits");

    public static readonly ScalableDimensionAutoScalingScalingPlanApi DynamodbTableWriteCapacityUnits = new(
        "dynamodb:table:WriteCapacityUnits");

    public static readonly ScalableDimensionAutoScalingScalingPlanApi DynamodbIndexReadCapacityUnits = new(
        "dynamodb:index:ReadCapacityUnits");

    public static readonly ScalableDimensionAutoScalingScalingPlanApi DynamodbIndexWriteCapacityUnits = new(
        "dynamodb:index:WriteCapacityUnits");

    public TResult Match<TResult>(Func<TResult> onAutoscalingAutoScalingGroupDesiredCapacity,
        Func<TResult> onEcsServiceDesiredCount,
        Func<TResult> onEc2SpotFleetRequestTargetCapacity,
        Func<TResult> onRdsClusterReadReplicaCount,
        Func<TResult> onDynamodbTableReadCapacityUnits,
        Func<TResult> onDynamodbTableWriteCapacityUnits,
        Func<TResult> onDynamodbIndexReadCapacityUnits,
        Func<TResult> onDynamodbIndexWriteCapacityUnits,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AutoscalingAutoScalingGroupDesiredCapacity => onAutoscalingAutoScalingGroupDesiredCapacity(),
            _ when this == EcsServiceDesiredCount => onEcsServiceDesiredCount(),
            _ when this == Ec2SpotFleetRequestTargetCapacity => onEc2SpotFleetRequestTargetCapacity(),
            _ when this == RdsClusterReadReplicaCount => onRdsClusterReadReplicaCount(),
            _ when this == DynamodbTableReadCapacityUnits => onDynamodbTableReadCapacityUnits(),
            _ when this == DynamodbTableWriteCapacityUnits => onDynamodbTableWriteCapacityUnits(),
            _ when this == DynamodbIndexReadCapacityUnits => onDynamodbIndexReadCapacityUnits(),
            _ when this == DynamodbIndexWriteCapacityUnits => onDynamodbIndexWriteCapacityUnits(),
            _ => otherwise(Value)
        };

    public void Match(Action onAutoscalingAutoScalingGroupDesiredCapacity,
        Action onEcsServiceDesiredCount,
        Action onEc2SpotFleetRequestTargetCapacity,
        Action onRdsClusterReadReplicaCount,
        Action onDynamodbTableReadCapacityUnits,
        Action onDynamodbTableWriteCapacityUnits,
        Action onDynamodbIndexReadCapacityUnits,
        Action onDynamodbIndexWriteCapacityUnits,
        Action<string> otherwise)
    {
        if (this == AutoscalingAutoScalingGroupDesiredCapacity) onAutoscalingAutoScalingGroupDesiredCapacity();
        else if (this == EcsServiceDesiredCount) onEcsServiceDesiredCount();
        else if (this == Ec2SpotFleetRequestTargetCapacity) onEc2SpotFleetRequestTargetCapacity();
        else if (this == RdsClusterReadReplicaCount) onRdsClusterReadReplicaCount();
        else if (this == DynamodbTableReadCapacityUnits) onDynamodbTableReadCapacityUnits();
        else if (this == DynamodbTableWriteCapacityUnits) onDynamodbTableWriteCapacityUnits();
        else if (this == DynamodbIndexReadCapacityUnits) onDynamodbIndexReadCapacityUnits();
        else if (this == DynamodbIndexWriteCapacityUnits) onDynamodbIndexWriteCapacityUnits();
        else otherwise(Value);
    }
}
