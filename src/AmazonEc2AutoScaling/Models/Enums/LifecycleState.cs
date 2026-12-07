using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// A description of the current lifecycle state. The Quarantined state is not used. For more information, see Amazon EC2 Auto Scaling instance lifecycle in the Amazon EC2 Auto Scaling User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LifecycleState>))]
public sealed class LifecycleState : OpenStringEnum<LifecycleState>
{
    private LifecycleState(string value) : base(value)
    {
    }

    public static readonly LifecycleState Pending = new("Pending");

    public static readonly LifecycleState PendingWait = new("Pending:Wait");

    public static readonly LifecycleState PendingProceed = new("Pending:Proceed");

    public static readonly LifecycleState Quarantined = new("Quarantined");

    public static readonly LifecycleState InService = new("InService");

    public static readonly LifecycleState Terminating = new("Terminating");

    public static readonly LifecycleState TerminatingWait = new("Terminating:Wait");

    public static readonly LifecycleState TerminatingProceed = new("Terminating:Proceed");

    public static readonly LifecycleState TerminatingRetained = new("Terminating:Retained");

    public static readonly LifecycleState Terminated = new("Terminated");

    public static readonly LifecycleState Detaching = new("Detaching");

    public static readonly LifecycleState Detached = new("Detached");

    public static readonly LifecycleState EnteringStandby = new("EnteringStandby");

    public static readonly LifecycleState Standby = new("Standby");

    public static readonly LifecycleState ReplacingRootVolume = new("ReplacingRootVolume");

    public static readonly LifecycleState ReplacingRootVolumeWait = new("ReplacingRootVolume:Wait");

    public static readonly LifecycleState ReplacingRootVolumeProceed = new("ReplacingRootVolume:Proceed");

    public static readonly LifecycleState RootVolumeReplaced = new("RootVolumeReplaced");

    public static readonly LifecycleState WarmedPending = new("Warmed:Pending");

    public static readonly LifecycleState WarmedPendingWait = new("Warmed:Pending:Wait");

    public static readonly LifecycleState WarmedPendingProceed = new("Warmed:Pending:Proceed");

    public static readonly LifecycleState WarmedPendingRetained = new("Warmed:Pending:Retained");

    public static readonly LifecycleState WarmedTerminating = new("Warmed:Terminating");

    public static readonly LifecycleState WarmedTerminatingWait = new("Warmed:Terminating:Wait");

    public static readonly LifecycleState WarmedTerminatingProceed = new("Warmed:Terminating:Proceed");

    public static readonly LifecycleState WarmedTerminatingRetained = new("Warmed:Terminating:Retained");

    public static readonly LifecycleState WarmedTerminated = new("Warmed:Terminated");

    public static readonly LifecycleState WarmedStopped = new("Warmed:Stopped");

    public static readonly LifecycleState WarmedRunning = new("Warmed:Running");

    public static readonly LifecycleState WarmedHibernated = new("Warmed:Hibernated");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onPendingWait,
        Func<TResult> onPendingProceed,
        Func<TResult> onQuarantined,
        Func<TResult> onInService,
        Func<TResult> onTerminating,
        Func<TResult> onTerminatingWait,
        Func<TResult> onTerminatingProceed,
        Func<TResult> onTerminatingRetained,
        Func<TResult> onTerminated,
        Func<TResult> onDetaching,
        Func<TResult> onDetached,
        Func<TResult> onEnteringStandby,
        Func<TResult> onStandby,
        Func<TResult> onReplacingRootVolume,
        Func<TResult> onReplacingRootVolumeWait,
        Func<TResult> onReplacingRootVolumeProceed,
        Func<TResult> onRootVolumeReplaced,
        Func<TResult> onWarmedPending,
        Func<TResult> onWarmedPendingWait,
        Func<TResult> onWarmedPendingProceed,
        Func<TResult> onWarmedPendingRetained,
        Func<TResult> onWarmedTerminating,
        Func<TResult> onWarmedTerminatingWait,
        Func<TResult> onWarmedTerminatingProceed,
        Func<TResult> onWarmedTerminatingRetained,
        Func<TResult> onWarmedTerminated,
        Func<TResult> onWarmedStopped,
        Func<TResult> onWarmedRunning,
        Func<TResult> onWarmedHibernated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == PendingWait => onPendingWait(),
            _ when this == PendingProceed => onPendingProceed(),
            _ when this == Quarantined => onQuarantined(),
            _ when this == InService => onInService(),
            _ when this == Terminating => onTerminating(),
            _ when this == TerminatingWait => onTerminatingWait(),
            _ when this == TerminatingProceed => onTerminatingProceed(),
            _ when this == TerminatingRetained => onTerminatingRetained(),
            _ when this == Terminated => onTerminated(),
            _ when this == Detaching => onDetaching(),
            _ when this == Detached => onDetached(),
            _ when this == EnteringStandby => onEnteringStandby(),
            _ when this == Standby => onStandby(),
            _ when this == ReplacingRootVolume => onReplacingRootVolume(),
            _ when this == ReplacingRootVolumeWait => onReplacingRootVolumeWait(),
            _ when this == ReplacingRootVolumeProceed => onReplacingRootVolumeProceed(),
            _ when this == RootVolumeReplaced => onRootVolumeReplaced(),
            _ when this == WarmedPending => onWarmedPending(),
            _ when this == WarmedPendingWait => onWarmedPendingWait(),
            _ when this == WarmedPendingProceed => onWarmedPendingProceed(),
            _ when this == WarmedPendingRetained => onWarmedPendingRetained(),
            _ when this == WarmedTerminating => onWarmedTerminating(),
            _ when this == WarmedTerminatingWait => onWarmedTerminatingWait(),
            _ when this == WarmedTerminatingProceed => onWarmedTerminatingProceed(),
            _ when this == WarmedTerminatingRetained => onWarmedTerminatingRetained(),
            _ when this == WarmedTerminated => onWarmedTerminated(),
            _ when this == WarmedStopped => onWarmedStopped(),
            _ when this == WarmedRunning => onWarmedRunning(),
            _ when this == WarmedHibernated => onWarmedHibernated(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onPendingWait,
        Action onPendingProceed,
        Action onQuarantined,
        Action onInService,
        Action onTerminating,
        Action onTerminatingWait,
        Action onTerminatingProceed,
        Action onTerminatingRetained,
        Action onTerminated,
        Action onDetaching,
        Action onDetached,
        Action onEnteringStandby,
        Action onStandby,
        Action onReplacingRootVolume,
        Action onReplacingRootVolumeWait,
        Action onReplacingRootVolumeProceed,
        Action onRootVolumeReplaced,
        Action onWarmedPending,
        Action onWarmedPendingWait,
        Action onWarmedPendingProceed,
        Action onWarmedPendingRetained,
        Action onWarmedTerminating,
        Action onWarmedTerminatingWait,
        Action onWarmedTerminatingProceed,
        Action onWarmedTerminatingRetained,
        Action onWarmedTerminated,
        Action onWarmedStopped,
        Action onWarmedRunning,
        Action onWarmedHibernated,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == PendingWait) onPendingWait();
        else if (this == PendingProceed) onPendingProceed();
        else if (this == Quarantined) onQuarantined();
        else if (this == InService) onInService();
        else if (this == Terminating) onTerminating();
        else if (this == TerminatingWait) onTerminatingWait();
        else if (this == TerminatingProceed) onTerminatingProceed();
        else if (this == TerminatingRetained) onTerminatingRetained();
        else if (this == Terminated) onTerminated();
        else if (this == Detaching) onDetaching();
        else if (this == Detached) onDetached();
        else if (this == EnteringStandby) onEnteringStandby();
        else if (this == Standby) onStandby();
        else if (this == ReplacingRootVolume) onReplacingRootVolume();
        else if (this == ReplacingRootVolumeWait) onReplacingRootVolumeWait();
        else if (this == ReplacingRootVolumeProceed) onReplacingRootVolumeProceed();
        else if (this == RootVolumeReplaced) onRootVolumeReplaced();
        else if (this == WarmedPending) onWarmedPending();
        else if (this == WarmedPendingWait) onWarmedPendingWait();
        else if (this == WarmedPendingProceed) onWarmedPendingProceed();
        else if (this == WarmedPendingRetained) onWarmedPendingRetained();
        else if (this == WarmedTerminating) onWarmedTerminating();
        else if (this == WarmedTerminatingWait) onWarmedTerminatingWait();
        else if (this == WarmedTerminatingProceed) onWarmedTerminatingProceed();
        else if (this == WarmedTerminatingRetained) onWarmedTerminatingRetained();
        else if (this == WarmedTerminated) onWarmedTerminated();
        else if (this == WarmedStopped) onWarmedStopped();
        else if (this == WarmedRunning) onWarmedRunning();
        else if (this == WarmedHibernated) onWarmedHibernated();
        else otherwise(Value);
    }
}
