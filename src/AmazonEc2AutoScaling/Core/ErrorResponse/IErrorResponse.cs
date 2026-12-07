using System.Threading;
using System.Threading.Tasks;
using AmazonEc2AutoScaling.Core.Models;

namespace AmazonEc2AutoScaling.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
