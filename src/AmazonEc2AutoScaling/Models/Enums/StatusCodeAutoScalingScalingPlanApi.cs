using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// The status of the scaling plan. Active - The scaling plan is active. ActiveWithProblems - The scaling plan is active, but the scaling configuration for one or more resources could not be applied. CreationInProgress - The scaling plan is being created. CreationFailed - The scaling plan could not be created. DeletionInProgress - The scaling plan is being deleted. DeletionFailed - The scaling plan could not be deleted. UpdateInProgress - The scaling plan is being updated. UpdateFailed - The scaling plan could not be updated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCodeAutoScalingScalingPlanApi>))]
public sealed class StatusCodeAutoScalingScalingPlanApi : OpenStringEnum<StatusCodeAutoScalingScalingPlanApi>
{
    private StatusCodeAutoScalingScalingPlanApi(string value) : base(value)
    {
    }

    public static readonly StatusCodeAutoScalingScalingPlanApi Active = new("Active");

    public static readonly StatusCodeAutoScalingScalingPlanApi ActiveWithProblems = new("ActiveWithProblems");

    public static readonly StatusCodeAutoScalingScalingPlanApi CreationInProgress = new("CreationInProgress");

    public static readonly StatusCodeAutoScalingScalingPlanApi CreationFailed = new("CreationFailed");

    public static readonly StatusCodeAutoScalingScalingPlanApi DeletionInProgress = new("DeletionInProgress");

    public static readonly StatusCodeAutoScalingScalingPlanApi DeletionFailed = new("DeletionFailed");

    public static readonly StatusCodeAutoScalingScalingPlanApi UpdateInProgress = new("UpdateInProgress");

    public static readonly StatusCodeAutoScalingScalingPlanApi UpdateFailed = new("UpdateFailed");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onActiveWithProblems,
        Func<TResult> onCreationInProgress,
        Func<TResult> onCreationFailed,
        Func<TResult> onDeletionInProgress,
        Func<TResult> onDeletionFailed,
        Func<TResult> onUpdateInProgress,
        Func<TResult> onUpdateFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == ActiveWithProblems => onActiveWithProblems(),
            _ when this == CreationInProgress => onCreationInProgress(),
            _ when this == CreationFailed => onCreationFailed(),
            _ when this == DeletionInProgress => onDeletionInProgress(),
            _ when this == DeletionFailed => onDeletionFailed(),
            _ when this == UpdateInProgress => onUpdateInProgress(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onActiveWithProblems,
        Action onCreationInProgress,
        Action onCreationFailed,
        Action onDeletionInProgress,
        Action onDeletionFailed,
        Action onUpdateInProgress,
        Action onUpdateFailed,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == ActiveWithProblems) onActiveWithProblems();
        else if (this == CreationInProgress) onCreationInProgress();
        else if (this == CreationFailed) onCreationFailed();
        else if (this == DeletionInProgress) onDeletionInProgress();
        else if (this == DeletionFailed) onDeletionFailed();
        else if (this == UpdateInProgress) onUpdateInProgress();
        else if (this == UpdateFailed) onUpdateFailed();
        else otherwise(Value);
    }
}
