using AmazonEc2AutoScaling.Core.Models;
using AmazonEc2AutoScaling.Servers;

namespace AmazonEc2AutoScaling;

public class Server
{
    private readonly ServerEnvironment _environment;
    private readonly ServerOptions _options;

    internal Server(ServerEnvironment environment, ServerOptions options)
    {
        _environment = environment;
        _options = options;
    }

    internal UrlTemplate Default(string path) => _options.Default.Resolve(_environment, path);
    internal UrlTemplate Secondary(string path) => _options.Secondary.Resolve(_environment, path);
}
