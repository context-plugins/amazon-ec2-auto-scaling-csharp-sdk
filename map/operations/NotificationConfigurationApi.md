<!-- Generated file — do not edit; regenerated with the SDK. -->

# NotificationConfigurationApi — operations

Accessor: `client.NotificationConfigurationApi` · Source: `src/AmazonEc2AutoScaling/Api/NotificationConfigurationApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteNotificationConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteNotificationConfiguration(DeleteNotificationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteNotificationConfigurationError>> DeleteNotificationConfigurationAsResult(DeleteNotificationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteNotificationConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteNotificationConfigurationRequest` | `src/AmazonEc2AutoScaling/Requests/NotificationConfigurationApi/DeleteNotificationConfigurationRequest.cs` |
| `ActionDeleteNotificationConfigurationRequest` | `src/AmazonEc2AutoScaling/Models/ActionDeleteNotificationConfigurationRequest.cs` |
| `DeleteNotificationConfigurationError` | `src/AmazonEc2AutoScaling/Errors/DeleteNotificationConfigurationError.cs` |

### DescribeNotificationConfigurations

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeNotificationConfigurations(DescribeNotificationConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeNotificationConfigurationsError>> DescribeNotificationConfigurationsAsResult(DescribeNotificationConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeNotificationConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeNotificationConfigurationsRequest` | `src/AmazonEc2AutoScaling/Requests/NotificationConfigurationApi/DescribeNotificationConfigurationsRequest.cs` |
| `ActionDescribeNotificationConfigurationsRequest` | `src/AmazonEc2AutoScaling/Models/ActionDescribeNotificationConfigurationsRequest.cs` |
| `DescribeNotificationConfigurationsError` | `src/AmazonEc2AutoScaling/Errors/DescribeNotificationConfigurationsError.cs` |

### PutNotificationConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `PutNotificationConfiguration(PutNotificationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutNotificationConfigurationError>> PutNotificationConfigurationAsResult(PutNotificationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutNotificationConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutNotificationConfigurationRequest` | `src/AmazonEc2AutoScaling/Requests/NotificationConfigurationApi/PutNotificationConfigurationRequest.cs` |
| `ActionPutNotificationConfigurationRequest` | `src/AmazonEc2AutoScaling/Models/ActionPutNotificationConfigurationRequest.cs` |
| `PutNotificationConfigurationError` | `src/AmazonEc2AutoScaling/Errors/PutNotificationConfigurationError.cs` |

