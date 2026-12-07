using AmazonEc2AutoScaling.Servers;

namespace AmazonEc2AutoScaling;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public SecondaryOptions Secondary { get; set; } = new();
}
