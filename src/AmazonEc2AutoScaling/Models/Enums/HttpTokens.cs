using System;
using System.Text.Json.Serialization;
using AmazonEc2AutoScaling.Core.Enum;

namespace AmazonEc2AutoScaling.Models.Enums;

/// <summary>
/// The state of token usage for your instance metadata requests. If the parameter is not specified in the request, the default state is optional. If the state is optional, you can choose to retrieve instance metadata with or without a signed token header on your request. If you retrieve the IAM role credentials without a token, the version 1.0 role credentials are returned. If you retrieve the IAM role credentials using a valid signed token, the version 2.0 role credentials are returned. If the state is required, you must send a signed token header with any instance metadata retrieval requests. I
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HttpTokens>))]
public sealed class HttpTokens : OpenStringEnum<HttpTokens>
{
    private HttpTokens(string value) : base(value)
    {
    }

    public static readonly HttpTokens Optional = new("optional");

    public static readonly HttpTokens Required = new("required");

    public TResult Match<TResult>(Func<TResult> onOptional,
        Func<TResult> onRequired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Optional => onOptional(),
            _ when this == Required => onRequired(),
            _ => otherwise(Value)
        };

    public void Match(Action onOptional, Action onRequired, Action<string> otherwise)
    {
        if (this == Optional) onOptional();
        else if (this == Required) onRequired();
        else otherwise(Value);
    }
}
