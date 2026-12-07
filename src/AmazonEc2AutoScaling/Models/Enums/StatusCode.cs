using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// The current status of the activity.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCode>))]
public sealed class StatusCode : OpenStringEnum<StatusCode>
{
    private StatusCode(string value) : base(value)
    {
    }

    public static readonly StatusCode PendingSpotBidPlacement = new("PendingSpotBidPlacement");

    public static readonly StatusCode WaitingForSpotInstanceRequestId = new("WaitingForSpotInstanceRequestId");

    public static readonly StatusCode WaitingForSpotInstanceId = new("WaitingForSpotInstanceId");

    public static readonly StatusCode WaitingForInstanceId = new("WaitingForInstanceId");

    public static readonly StatusCode PreInService = new("PreInService");

    public static readonly StatusCode InProgress = new("InProgress");

    public static readonly StatusCode WaitingForElbConnectionDraining = new("WaitingForELBConnectionDraining");

    public static readonly StatusCode MidLifecycleAction = new("MidLifecycleAction");

    public static readonly StatusCode WaitingForInstanceWarmup = new("WaitingForInstanceWarmup");

    public static readonly StatusCode Successful = new("Successful");

    public static readonly StatusCode Failed = new("Failed");

    public static readonly StatusCode Cancelled = new("Cancelled");

    public static readonly StatusCode WaitingForConnectionDraining = new("WaitingForConnectionDraining");

    public static readonly StatusCode WaitingForInPlaceUpdateToStart = new("WaitingForInPlaceUpdateToStart");

    public static readonly StatusCode WaitingForInPlaceUpdateToFinalize = new("WaitingForInPlaceUpdateToFinalize");

    public static readonly StatusCode InPlaceUpdateInProgress = new("InPlaceUpdateInProgress");

    public TResult Match<TResult>(Func<TResult> onPendingSpotBidPlacement,
        Func<TResult> onWaitingForSpotInstanceRequestId,
        Func<TResult> onWaitingForSpotInstanceId,
        Func<TResult> onWaitingForInstanceId,
        Func<TResult> onPreInService,
        Func<TResult> onInProgress,
        Func<TResult> onWaitingForElbConnectionDraining,
        Func<TResult> onMidLifecycleAction,
        Func<TResult> onWaitingForInstanceWarmup,
        Func<TResult> onSuccessful,
        Func<TResult> onFailed,
        Func<TResult> onCancelled,
        Func<TResult> onWaitingForConnectionDraining,
        Func<TResult> onWaitingForInPlaceUpdateToStart,
        Func<TResult> onWaitingForInPlaceUpdateToFinalize,
        Func<TResult> onInPlaceUpdateInProgress,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PendingSpotBidPlacement => onPendingSpotBidPlacement(),
            _ when this == WaitingForSpotInstanceRequestId => onWaitingForSpotInstanceRequestId(),
            _ when this == WaitingForSpotInstanceId => onWaitingForSpotInstanceId(),
            _ when this == WaitingForInstanceId => onWaitingForInstanceId(),
            _ when this == PreInService => onPreInService(),
            _ when this == InProgress => onInProgress(),
            _ when this == WaitingForElbConnectionDraining => onWaitingForElbConnectionDraining(),
            _ when this == MidLifecycleAction => onMidLifecycleAction(),
            _ when this == WaitingForInstanceWarmup => onWaitingForInstanceWarmup(),
            _ when this == Successful => onSuccessful(),
            _ when this == Failed => onFailed(),
            _ when this == Cancelled => onCancelled(),
            _ when this == WaitingForConnectionDraining => onWaitingForConnectionDraining(),
            _ when this == WaitingForInPlaceUpdateToStart => onWaitingForInPlaceUpdateToStart(),
            _ when this == WaitingForInPlaceUpdateToFinalize => onWaitingForInPlaceUpdateToFinalize(),
            _ when this == InPlaceUpdateInProgress => onInPlaceUpdateInProgress(),
            _ => otherwise(Value)
        };

    public void Match(Action onPendingSpotBidPlacement,
        Action onWaitingForSpotInstanceRequestId,
        Action onWaitingForSpotInstanceId,
        Action onWaitingForInstanceId,
        Action onPreInService,
        Action onInProgress,
        Action onWaitingForElbConnectionDraining,
        Action onMidLifecycleAction,
        Action onWaitingForInstanceWarmup,
        Action onSuccessful,
        Action onFailed,
        Action onCancelled,
        Action onWaitingForConnectionDraining,
        Action onWaitingForInPlaceUpdateToStart,
        Action onWaitingForInPlaceUpdateToFinalize,
        Action onInPlaceUpdateInProgress,
        Action<string> otherwise)
    {
        if (this == PendingSpotBidPlacement) onPendingSpotBidPlacement();
        else if (this == WaitingForSpotInstanceRequestId) onWaitingForSpotInstanceRequestId();
        else if (this == WaitingForSpotInstanceId) onWaitingForSpotInstanceId();
        else if (this == WaitingForInstanceId) onWaitingForInstanceId();
        else if (this == PreInService) onPreInService();
        else if (this == InProgress) onInProgress();
        else if (this == WaitingForElbConnectionDraining) onWaitingForElbConnectionDraining();
        else if (this == MidLifecycleAction) onMidLifecycleAction();
        else if (this == WaitingForInstanceWarmup) onWaitingForInstanceWarmup();
        else if (this == Successful) onSuccessful();
        else if (this == Failed) onFailed();
        else if (this == Cancelled) onCancelled();
        else if (this == WaitingForConnectionDraining) onWaitingForConnectionDraining();
        else if (this == WaitingForInPlaceUpdateToStart) onWaitingForInPlaceUpdateToStart();
        else if (this == WaitingForInPlaceUpdateToFinalize) onWaitingForInPlaceUpdateToFinalize();
        else if (this == InPlaceUpdateInProgress) onInPlaceUpdateInProgress();
        else otherwise(Value);
    }
}
