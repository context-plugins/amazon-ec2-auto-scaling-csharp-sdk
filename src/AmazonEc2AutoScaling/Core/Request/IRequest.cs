using System.Net.Http;

namespace AmazonEc2AutoScaling.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
