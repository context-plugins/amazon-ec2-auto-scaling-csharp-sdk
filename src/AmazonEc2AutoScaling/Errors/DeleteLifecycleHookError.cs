using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonEc2AutoScaling.Core.ErrorResponse;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Errors;

public sealed class DeleteLifecycleHookError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteLifecycleHookError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteLifecycleHookError AsNoContent(RawError value) => new(Optional<RawError>.Some(value), default);

    private static DeleteLifecycleHookError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RawError, TResult> onNoContent, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteLifecycleHookError)} holds no value.")
        };

    public void Match(Action<RawError> onNoContent, Action<RawError> otherwise)
    {
        if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteLifecycleHookError)} holds no value.");
    }

    private static Task<DeleteLifecycleHookError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            500 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteLifecycleHookError> Response { get; } = new(Create);
}
