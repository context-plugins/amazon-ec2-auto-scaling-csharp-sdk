using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// The current status for the instance refresh operation: Pending - The request was created, but the instance refresh has not started. InProgress - An instance refresh is in progress. Successful - An instance refresh completed successfully. Failed - An instance refresh failed to complete. You can troubleshoot using the status reason and the scaling activities. Cancelling - An ongoing instance refresh is being cancelled. Cancelled - The instance refresh is cancelled. RollbackInProgress - An instance refresh is being rolled back. RollbackFailed - The rollback failed to complete. You can troubleshoo
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAutoScalingOperationsApi>))]
public sealed class StatusAutoScalingOperationsApi : OpenStringEnum<StatusAutoScalingOperationsApi>
{
    private StatusAutoScalingOperationsApi(string value) : base(value)
    {
    }

    public static readonly StatusAutoScalingOperationsApi Pending = new("Pending");

    public static readonly StatusAutoScalingOperationsApi InProgress = new("InProgress");

    public static readonly StatusAutoScalingOperationsApi Successful = new("Successful");

    public static readonly StatusAutoScalingOperationsApi Failed = new("Failed");

    public static readonly StatusAutoScalingOperationsApi Cancelling = new("Cancelling");

    public static readonly StatusAutoScalingOperationsApi Cancelled = new("Cancelled");

    public static readonly StatusAutoScalingOperationsApi RollbackInProgress = new("RollbackInProgress");

    public static readonly StatusAutoScalingOperationsApi RollbackFailed = new("RollbackFailed");

    public static readonly StatusAutoScalingOperationsApi RollbackSuccessful = new("RollbackSuccessful");

    public static readonly StatusAutoScalingOperationsApi Baking = new("Baking");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onInProgress,
        Func<TResult> onSuccessful,
        Func<TResult> onFailed,
        Func<TResult> onCancelling,
        Func<TResult> onCancelled,
        Func<TResult> onRollbackInProgress,
        Func<TResult> onRollbackFailed,
        Func<TResult> onRollbackSuccessful,
        Func<TResult> onBaking,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == InProgress => onInProgress(),
            _ when this == Successful => onSuccessful(),
            _ when this == Failed => onFailed(),
            _ when this == Cancelling => onCancelling(),
            _ when this == Cancelled => onCancelled(),
            _ when this == RollbackInProgress => onRollbackInProgress(),
            _ when this == RollbackFailed => onRollbackFailed(),
            _ when this == RollbackSuccessful => onRollbackSuccessful(),
            _ when this == Baking => onBaking(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onInProgress,
        Action onSuccessful,
        Action onFailed,
        Action onCancelling,
        Action onCancelled,
        Action onRollbackInProgress,
        Action onRollbackFailed,
        Action onRollbackSuccessful,
        Action onBaking,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == InProgress) onInProgress();
        else if (this == Successful) onSuccessful();
        else if (this == Failed) onFailed();
        else if (this == Cancelling) onCancelling();
        else if (this == Cancelled) onCancelled();
        else if (this == RollbackInProgress) onRollbackInProgress();
        else if (this == RollbackFailed) onRollbackFailed();
        else if (this == RollbackSuccessful) onRollbackSuccessful();
        else if (this == Baking) onBaking();
        else otherwise(Value);
    }
}
