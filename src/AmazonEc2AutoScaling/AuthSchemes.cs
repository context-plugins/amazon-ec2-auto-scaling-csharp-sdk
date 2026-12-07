using AmazonEc2AutoScaling.Core;
using AmazonEc2AutoScaling.Core.Authentication;
using AmazonEc2AutoScaling.Core.Authentication.ApiKey;

namespace AmazonEc2AutoScaling;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonEc2AutoScalingClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_EC2_AUTO_SCALING_SIGV4"));
    }
}
