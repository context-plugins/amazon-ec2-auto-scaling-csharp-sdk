<!-- Generated file — do not edit; regenerated with the SDK. -->

# LaunchConfigurationApi — operations

Accessor: `client.LaunchConfigurationApi` · Source: `src/AmazonEc2AutoScaling/Api/LaunchConfigurationApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLaunchConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLaunchConfiguration(CreateLaunchConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateLaunchConfigurationError>> CreateLaunchConfigurationAsResult(CreateLaunchConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateLaunchConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLaunchConfigurationRequest` | `src/AmazonEc2AutoScaling/Requests/LaunchConfigurationApi/CreateLaunchConfigurationRequest.cs` |
| `ActionCreateLaunchConfigurationRequest` | `src/AmazonEc2AutoScaling/Models/ActionCreateLaunchConfigurationRequest.cs` |
| `CreateLaunchConfigurationError` | `src/AmazonEc2AutoScaling/Errors/CreateLaunchConfigurationError.cs` |

### DeleteLaunchConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLaunchConfiguration(DeleteLaunchConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteLaunchConfigurationError>> DeleteLaunchConfigurationAsResult(DeleteLaunchConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteLaunchConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLaunchConfigurationRequest` | `src/AmazonEc2AutoScaling/Requests/LaunchConfigurationApi/DeleteLaunchConfigurationRequest.cs` |
| `ActionDeleteLaunchConfigurationRequest` | `src/AmazonEc2AutoScaling/Models/ActionDeleteLaunchConfigurationRequest.cs` |
| `DeleteLaunchConfigurationError` | `src/AmazonEc2AutoScaling/Errors/DeleteLaunchConfigurationError.cs` |

### DescribeLaunchConfigurations

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLaunchConfigurations(DescribeLaunchConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeLaunchConfigurationsError>> DescribeLaunchConfigurationsAsResult(DescribeLaunchConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeLaunchConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeLaunchConfigurationsRequest` | `src/AmazonEc2AutoScaling/Requests/LaunchConfigurationApi/DescribeLaunchConfigurationsRequest.cs` |
| `ActionDescribeLaunchConfigurationsRequest` | `src/AmazonEc2AutoScaling/Models/ActionDescribeLaunchConfigurationsRequest.cs` |
| `DescribeLaunchConfigurationsError` | `src/AmazonEc2AutoScaling/Errors/DescribeLaunchConfigurationsError.cs` |

