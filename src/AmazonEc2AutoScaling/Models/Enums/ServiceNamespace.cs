using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// The namespace of the AWS service.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ServiceNamespace>))]
public sealed class ServiceNamespace : OpenStringEnum<ServiceNamespace>
{
    private ServiceNamespace(string value) : base(value)
    {
    }

    public static readonly ServiceNamespace Autoscaling = new("autoscaling");

    public static readonly ServiceNamespace Ecs = new("ecs");

    public static readonly ServiceNamespace Ec2 = new("ec2");

    public static readonly ServiceNamespace Rds = new("rds");

    public static readonly ServiceNamespace Dynamodb = new("dynamodb");

    public TResult Match<TResult>(Func<TResult> onAutoscaling,
        Func<TResult> onEcs,
        Func<TResult> onEc2,
        Func<TResult> onRds,
        Func<TResult> onDynamodb,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Autoscaling => onAutoscaling(),
            _ when this == Ecs => onEcs(),
            _ when this == Ec2 => onEc2(),
            _ when this == Rds => onRds(),
            _ when this == Dynamodb => onDynamodb(),
            _ => otherwise(Value)
        };

    public void Match(Action onAutoscaling,
        Action onEcs,
        Action onEc2,
        Action onRds,
        Action onDynamodb,
        Action<string> otherwise)
    {
        if (this == Autoscaling) onAutoscaling();
        else if (this == Ecs) onEcs();
        else if (this == Ec2) onEc2();
        else if (this == Rds) onRds();
        else if (this == Dynamodb) onDynamodb();
        else otherwise(Value);
    }
}
