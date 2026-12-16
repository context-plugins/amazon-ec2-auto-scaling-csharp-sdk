using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonEc2AutoScaling.Core;
using AmazonEc2AutoScaling.Core.Exceptions;
using AmazonEc2AutoScaling.Core.Models;
using AmazonEc2AutoScaling.Core.Request;
using AmazonEc2AutoScaling.Core.Response;
using AmazonEc2AutoScaling.Errors;
using AmazonEc2AutoScaling.Requests.NotificationConfigurationApi;

namespace AmazonEc2AutoScaling.Api;

public sealed class NotificationConfigurationApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal NotificationConfigurationApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Notification Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteNotificationConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the specified notification.
    /// </remarks>
    public Task DeleteNotificationConfiguration(DeleteNotificationConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/?Action=DeleteNotificationConfiguration"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(new Param("body", request.Body)),
            VoidResponse.Instance,
            DeleteNotificationConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Notification Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="DeleteNotificationConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Deletes the specified notification.
    /// </remarks>
    public Task<ApiResult<VoidResponse, DeleteNotificationConfigurationError>> DeleteNotificationConfigurationAsResult(DeleteNotificationConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/?Action=DeleteNotificationConfiguration"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(new Param("body", request.Body)),
            VoidResponse.Instance,
            DeleteNotificationConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Notification Configurations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeNotificationConfigurationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about the Amazon SNS notifications that are configured for one or more Auto Scaling groups.
    /// </remarks>
    public Task DescribeNotificationConfigurations(DescribeNotificationConfigurationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/?Action=DescribeNotificationConfigurations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(new Param("body", request.Body)),
            VoidResponse.Instance,
            DescribeNotificationConfigurationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Notification Configurations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="DescribeNotificationConfigurationsError"/> instance.</returns>
    /// <remarks>
    /// Gets information about the Amazon SNS notifications that are configured for one or more Auto Scaling groups.
    /// </remarks>
    public Task<ApiResult<VoidResponse, DescribeNotificationConfigurationsError>> DescribeNotificationConfigurationsAsResult(DescribeNotificationConfigurationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/?Action=DescribeNotificationConfigurations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(new Param("body", request.Body)),
            VoidResponse.Instance,
            DescribeNotificationConfigurationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Notification Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutNotificationConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Configures an Auto Scaling group to send notifications when specified events take place. Subscribers to the specified topic can have messages delivered to an endpoint such as a web server or an email address. This configuration overwrites any existing configuration. For more information, see Amazon SNS notification options for Amazon EC2 Auto Scaling in the Amazon EC2 Auto Scaling User Guide. If you exceed your maximum limit of SNS topics, which is 10 per Auto Scaling group, the call fails.
    /// </remarks>
    public Task PutNotificationConfiguration(PutNotificationConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/?Action=PutNotificationConfiguration"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(new Param("body", request.Body)),
            VoidResponse.Instance,
            PutNotificationConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Notification Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="PutNotificationConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Configures an Auto Scaling group to send notifications when specified events take place. Subscribers to the specified topic can have messages delivered to an endpoint such as a web server or an email address. This configuration overwrites any existing configuration. For more information, see Amazon SNS notification options for Amazon EC2 Auto Scaling in the Amazon EC2 Auto Scaling User Guide. If you exceed your maximum limit of SNS topics, which is 10 per Auto Scaling group, the call fails.
    /// </remarks>
    public Task<ApiResult<VoidResponse, PutNotificationConfigurationError>> PutNotificationConfigurationAsResult(PutNotificationConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/?Action=PutNotificationConfiguration"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(new Param("body", request.Body)),
            VoidResponse.Instance,
            PutNotificationConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
