using GIT.TransactionIdempotency.BL.Services;
using GIT.TransactionIdempotency.DL.Models;
using Microsoft.Extensions.Logging;
using NSubstitute;
using System.Net;
using UnitTests.Mocks.HTTP;

namespace UnitTests.Services.TodoServiceTests
{
    public class GetTodoByIDTest
    {
        [Fact]
        public async Task GetTodoById_ReturnsSuccess_WhenTodoExists()
        {
            // Arrange
            var expected = new Todo { Id = 1, Title = "Test", Completed = false };

            var httpClient = HttpClientMock.CreateHttpClientWithResponse(expected, HttpStatusCode.OK);
            var httpClientFactory = Substitute.For<IHttpClientFactory>();
            httpClientFactory.CreateClient("JsonPlaceholder").Returns(httpClient);

            var logger = Substitute.For<ILogger<TodoService>>();
            var service = new TodoService(httpClientFactory, logger);

            // Act
            var result = await service.GetTodoById(1);

            // Assert
            Assert.True(result.IsSuccessful);
            Assert.Equal(expected.Id, result.Value.Id);
        }

        [Fact]
        public async Task GetTodoById_ReturnsNotFound_WhenTodoDoesNotExist()
        {
            // Arrange
            var httpClient = HttpClientMock.CreateHttpClientWithResponse(null, HttpStatusCode.NotFound);
            var httpClientFactory = Substitute.For<IHttpClientFactory>();
            httpClientFactory.CreateClient("JsonPlaceholder").Returns(httpClient);

            var logger = Substitute.For<ILogger<TodoService>>();
            var service = new TodoService(httpClientFactory, logger);

            // Act
            var result = await service.GetTodoById(99);

            // Assert
            Assert.False(result.IsSuccessful);
            Assert.True(result.IsNotFoundError);
            Assert.Equal("Todo with ID: 99 was not found!", result.ExceptionMessage);
        }
    }

}
