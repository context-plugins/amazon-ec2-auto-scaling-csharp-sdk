using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// Specifies whether to retry asynchronously if the synchronous launch fails. Valid values are NONE (default, no async retry) and RETRY_WITH_GROUP_CONFIGURATION (increase desired capacity and retry with group configuration).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RetryStrategy>))]
public sealed class RetryStrategy : OpenStringEnum<RetryStrategy>
{
    private RetryStrategy(string value) : base(value)
    {
    }

    public static readonly RetryStrategy RetryWithGroupConfiguration = new("retry-with-group-configuration");

    public static readonly RetryStrategy None = new("none");

    public TResult Match<TResult>(Func<TResult> onRetryWithGroupConfiguration,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RetryWithGroupConfiguration => onRetryWithGroupConfiguration(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onRetryWithGroupConfiguration, Action onNone, Action<string> otherwise)
    {
        if (this == RetryWithGroupConfiguration) onRetryWithGroupConfiguration();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
