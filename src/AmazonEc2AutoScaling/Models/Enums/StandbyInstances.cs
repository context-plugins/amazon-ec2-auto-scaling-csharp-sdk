using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// Choose the behavior that you want Amazon EC2 Auto Scaling to use if instances in Standby state are found. The following lists the valid values: Terminate Amazon EC2 Auto Scaling terminates instances that are in Standby. Ignore Amazon EC2 Auto Scaling ignores instances that are in Standby and continues to replace instances that are in the InService state. Wait (default) Amazon EC2 Auto Scaling waits one hour for you to return the instances to service. Otherwise, the instance refresh will fail.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StandbyInstances>))]
public sealed class StandbyInstances : OpenStringEnum<StandbyInstances>
{
    private StandbyInstances(string value) : base(value)
    {
    }

    public static readonly StandbyInstances Terminate = new("Terminate");

    public static readonly StandbyInstances Ignore = new("Ignore");

    public static readonly StandbyInstances Wait = new("Wait");

    public TResult Match<TResult>(Func<TResult> onTerminate,
        Func<TResult> onIgnore,
        Func<TResult> onWait,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Terminate => onTerminate(),
            _ when this == Ignore => onIgnore(),
            _ when this == Wait => onWait(),
            _ => otherwise(Value)
        };

    public void Match(Action onTerminate, Action onIgnore, Action onWait, Action<string> otherwise)
    {
        if (this == Terminate) onTerminate();
        else if (this == Ignore) onIgnore();
        else if (this == Wait) onWait();
        else otherwise(Value);
    }
}
