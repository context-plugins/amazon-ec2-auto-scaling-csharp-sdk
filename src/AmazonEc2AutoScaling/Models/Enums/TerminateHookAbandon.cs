using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// Specifies the action when a termination lifecycle hook is abandoned due to failure, timeout, or explicit abandonment (calling CompleteLifecycleAction). Set to retain to move instances to a retained state. Set to terminate for default termination behavior. Retained instances don't count toward desired capacity and remain until you call TerminateInstanceInAutoScalingGroup.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TerminateHookAbandon>))]
public sealed class TerminateHookAbandon : OpenStringEnum<TerminateHookAbandon>
{
    private TerminateHookAbandon(string value) : base(value)
    {
    }

    public static readonly TerminateHookAbandon Retain = new("retain");

    public static readonly TerminateHookAbandon Terminate = new("terminate");

    public TResult Match<TResult>(Func<TResult> onRetain, Func<TResult> onTerminate, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Retain => onRetain(),
            _ when this == Terminate => onTerminate(),
            _ => otherwise(Value)
        };

    public void Match(Action onRetain, Action onTerminate, Action<string> otherwise)
    {
        if (this == Retain) onRetain();
        else if (this == Terminate) onTerminate();
        else otherwise(Value);
    }
}
