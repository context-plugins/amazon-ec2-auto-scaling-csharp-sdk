using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// The instance state to transition to after the lifecycle actions are complete.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PoolState>))]
public sealed class PoolState : OpenStringEnum<PoolState>
{
    private PoolState(string value) : base(value)
    {
    }

    public static readonly PoolState Stopped = new("Stopped");

    public static readonly PoolState Running = new("Running");

    public static readonly PoolState Hibernated = new("Hibernated");

    public TResult Match<TResult>(Func<TResult> onStopped,
        Func<TResult> onRunning,
        Func<TResult> onHibernated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Stopped => onStopped(),
            _ when this == Running => onRunning(),
            _ when this == Hibernated => onHibernated(),
            _ => otherwise(Value)
        };

    public void Match(Action onStopped, Action onRunning, Action onHibernated, Action<string> otherwise)
    {
        if (this == Stopped) onStopped();
        else if (this == Running) onRunning();
        else if (this == Hibernated) onHibernated();
        else otherwise(Value);
    }
}
