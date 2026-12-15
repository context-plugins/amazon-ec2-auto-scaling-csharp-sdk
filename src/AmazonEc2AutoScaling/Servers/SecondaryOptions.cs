using System;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Servers;

public class SecondaryOptions
{
    public ProductionOptions Production { get; set; } = new();

    internal UrlTemplate Resolve(ServerEnvironment environment, string path) =>
        environment switch
        {
            ServerEnvironment.Production => new UrlTemplate(
                Production.BaseUrl,
                path,
                [new ServerVariable("region", Production.Region)]),
            _ => throw new ArgumentOutOfRangeException(
                nameof(environment),
                environment,
                $"{nameof(ServerEnvironment)} holds no known value.")
        };

    public class ProductionOptions
    {
        public string BaseUrl { get; set; } = "https://autoscaling-plans.{region}.amazonaws.com";
        public string Region { get; set; } = "us-east-1";
    }
}
