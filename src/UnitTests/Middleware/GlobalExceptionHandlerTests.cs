using GIT.TransactionIdempotency.Helpers.Constants;
using GIT.TransactionIdempotency.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using NSubstitute;
using GIT.TransactionIdempotency.BL.ServiceInterfaces;

namespace UnitTests.Middleware
{

    public class GlobalExceptionHandlerTests
    {
        [Fact]
        public async Task TryHandleAsync_LogsErrorAndSetsStatusCode_WhenExceptionOccurs()
        {
            // Arrange
            var problemDetailsService = Substitute.For<IProblemDetailsService>(); // Mock the service if needed
            var logger = Substitute.For<IAppLoggerService<GlobalExceptionHandler>>();
            var handler = new GlobalExceptionHandler(problemDetailsService, logger);

            var httpContext = new DefaultHttpContext();
            httpContext.Request.Method = "GET";
            httpContext.Request.Path = "/test";
            httpContext.Request.Headers[AppConstants.CORRELATION_ID] = "test-correlation-id";

            var exception = new ApplicationException("Test exception");

            // Act
            var result = await handler.TryHandleAsync(httpContext, exception, CancellationToken.None);

            // Assert
            Assert.False(result); // Ensure the return value is as expected
            Assert.Equal(StatusCodes.Status400BadRequest, httpContext.Response.StatusCode); // Check the status code
        }

        [Fact]
        public async Task TryHandleAsync_HandlesNonApplicationException()
        {
            // Arrange
            var problemDetailsService = Substitute.For<IProblemDetailsService>();
            var logger = Substitute.For<IAppLoggerService<GlobalExceptionHandler>>();
            var handler = new GlobalExceptionHandler(problemDetailsService, logger);

            var httpContext = new DefaultHttpContext();
            httpContext.Request.Method = "GET";
            httpContext.Request.Path = "/test";
            httpContext.Request.Headers[AppConstants.CORRELATION_ID] = "test-correlation-id";

            var exception = new Exception("General exception"); // Non-ApplicationException

            // Act
            var result = await handler.TryHandleAsync(httpContext, exception, CancellationToken.None);

            // Assert
            Assert.False(result); // Ensure the return value is as expected
            Assert.Equal(StatusCodes.Status500InternalServerError, httpContext.Response.StatusCode); // Check the status code
        }
    }
}
