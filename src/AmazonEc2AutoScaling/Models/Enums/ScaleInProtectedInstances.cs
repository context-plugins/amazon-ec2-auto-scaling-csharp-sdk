using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// Choose the behavior that you want Amazon EC2 Auto Scaling to use if instances protected from scale in are found. The following lists the valid values: Refresh Amazon EC2 Auto Scaling replaces instances that are protected from scale in. Ignore Amazon EC2 Auto Scaling ignores instances that are protected from scale in and continues to replace instances that are not protected. Wait (default) Amazon EC2 Auto Scaling waits one hour for you to remove scale-in protection. Otherwise, the instance refresh will fail.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScaleInProtectedInstances>))]
public sealed class ScaleInProtectedInstances : OpenStringEnum<ScaleInProtectedInstances>
{
    private ScaleInProtectedInstances(string value) : base(value)
    {
    }

    public static readonly ScaleInProtectedInstances Refresh = new("Refresh");

    public static readonly ScaleInProtectedInstances Ignore = new("Ignore");

    public static readonly ScaleInProtectedInstances Wait = new("Wait");

    public TResult Match<TResult>(Func<TResult> onRefresh,
        Func<TResult> onIgnore,
        Func<TResult> onWait,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Refresh => onRefresh(),
            _ when this == Ignore => onIgnore(),
            _ when this == Wait => onWait(),
            _ => otherwise(Value)
        };

    public void Match(Action onRefresh, Action onIgnore, Action onWait, Action<string> otherwise)
    {
        if (this == Refresh) onRefresh();
        else if (this == Ignore) onIgnore();
        else if (this == Wait) onWait();
        else otherwise(Value);
    }
}
