using System.Net.Http;
using AmazonEc2AutoScaling.Api;
using AmazonEc2AutoScaling.Core;
using AmazonEc2AutoScaling.Core.Configuration;
using AmazonEc2AutoScaling.Core.Logging;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling;

/// <summary>
/// Generated from AWS's published Smithy model for Auto Scaling. 4 operation(s).
/// </summary>
public sealed class AmazonEc2AutoScalingClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonEc2AutoScalingClient(HttpClient httpClient, AmazonEc2AutoScalingClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonEc2AutoScalingClient/2011-01-01 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2011-01-01"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_EC2_AUTO_SCALING_LOG"),
            "AmazonEc2AutoScalingClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public AutoScalingGroupApi AutoScalingGroupApi => field ??= new AutoScalingGroupApi(_rawClient, _server, _auth);

    public LaunchConfigurationApi LaunchConfigurationApi =>
        field ??= new LaunchConfigurationApi(_rawClient, _server, _auth);

    public LifecycleHookApi LifecycleHookApi => field ??= new LifecycleHookApi(_rawClient, _server, _auth);

    public LoadBalancer LoadBalancer => field ??= new LoadBalancer(_rawClient, _server, _auth);

    public LoadBalancerTargetGroup LoadBalancerTargetGroup =>
        field ??= new LoadBalancerTargetGroup(_rawClient, _server, _auth);

    public NotificationConfigurationApi NotificationConfigurationApi =>
        field ??= new NotificationConfigurationApi(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Policy Policy => field ??= new Policy(_rawClient, _server, _auth);

    public ScalingPlanApi ScalingPlanApi => field ??= new ScalingPlanApi(_rawClient, _server, _auth);

    public ScheduledAction ScheduledAction => field ??= new ScheduledAction(_rawClient, _server, _auth);

    public TrafficSource TrafficSource => field ??= new TrafficSource(_rawClient, _server, _auth);

    public WarmPool WarmPool => field ??= new WarmPool(_rawClient, _server, _auth);
}
