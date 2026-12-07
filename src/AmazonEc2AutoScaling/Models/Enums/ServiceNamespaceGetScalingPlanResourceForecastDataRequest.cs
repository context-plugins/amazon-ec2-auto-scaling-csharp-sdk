using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// The namespace of the AWS service. The only valid value is autoscaling.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ServiceNamespaceGetScalingPlanResourceForecastDataRequest>))]
public sealed class ServiceNamespaceGetScalingPlanResourceForecastDataRequest : OpenStringEnum<ServiceNamespaceGetScalingPlanResourceForecastDataRequest>
{
    private ServiceNamespaceGetScalingPlanResourceForecastDataRequest(string value) : base(value)
    {
    }

    public static readonly ServiceNamespaceGetScalingPlanResourceForecastDataRequest Autoscaling = new("autoscaling");

    public static readonly ServiceNamespaceGetScalingPlanResourceForecastDataRequest Ecs = new("ecs");

    public static readonly ServiceNamespaceGetScalingPlanResourceForecastDataRequest Ec2 = new("ec2");

    public static readonly ServiceNamespaceGetScalingPlanResourceForecastDataRequest Rds = new("rds");

    public static readonly ServiceNamespaceGetScalingPlanResourceForecastDataRequest Dynamodb = new("dynamodb");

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
