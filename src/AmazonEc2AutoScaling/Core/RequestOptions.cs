using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using AmazonEc2AutoScaling.Core.Hooks;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Core;

public sealed record RequestOptions
{
    public LogLevel? LogLevel { get; init; }

    public IReadOnlyList<HeaderParam>? Headers { get; init; }

    public IReadOnlyList<SdkHook>? Hooks { get; init; }

    public TimeSpan? Timeout { get; init; }

    public int? MaxRetries { get; init; }
}
