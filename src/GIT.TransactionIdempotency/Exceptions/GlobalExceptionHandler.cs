using GIT.TransactionIdempotency.BL.ServiceInterfaces;
using GIT.TransactionIdempotency.Exceptions.Helpers;
using Microsoft.AspNetCore.Diagnostics;

namespace GIT.TransactionIdempotency.Exceptions
{
    public sealed class GlobalExceptionHandler(
        IProblemDetailsService problemDetailsService,
        IAppLoggerService<GlobalExceptionHandler> logger
        ) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            int statusCode = ExceptionToStatusCodeHelper.GetStatus(exception);
            httpContext.Response.StatusCode = statusCode;

            logger.LogError(
                 exception,
                 "Exception occurred for request: {RequestMethod} {RequestPath}, Status code: {status}, Exception message: {message}, X-Correlation-ID: {CorrelationId}",
                 httpContext,
                 statusCode
                );

            return false;
        }

    }

}
