using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// Sets the instance state to transition to after the lifecycle actions are complete. Default is Stopped.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PoolStateVariantWqrdss>))]
public sealed class PoolStateVariantWqrdss : OpenStringEnum<PoolStateVariantWqrdss>
{
    private PoolStateVariantWqrdss(string value) : base(value)
    {
    }

    public static readonly PoolStateVariantWqrdss Stopped = new("Stopped");

    public static readonly PoolStateVariantWqrdss Running = new("Running");

    public static readonly PoolStateVariantWqrdss Hibernated = new("Hibernated");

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
