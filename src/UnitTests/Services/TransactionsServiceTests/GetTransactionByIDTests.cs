using GIT.TransactionIdempotency.BL.ServiceInterfaces;
using GIT.TransactionIdempotency.BL.Services;
using GIT.TransactionIdempotency.DL.Entities.TranIdempotency.DB;
using Microsoft.EntityFrameworkCore;
using NSubstitute;
using UnitTests.Mocks.DB;

namespace UnitTests.Services.TransactionsServiceTests
{
    public class GetTransactionByIDTests : IClassFixture<DummyTransactionFixture>
    {
        private readonly ITransactionsService _service;

        public GetTransactionByIDTests(DummyTransactionFixture fixture)
        {
            // load mocked data before each test
            _service = new TransactionsService(fixture._dbContext);
        }

        [Fact]
        public async Task GetTransactionByID_InvalidID_ReturnsValidationError()
        {
            // Arrange
            var dbContext = Substitute.For<tranIdempotencyContext>(new DbContextOptions<tranIdempotencyContext>());
            var service = new TransactionsService(dbContext);

            int invalidID = 0;

            // Act
            var result = await service.GetTransactionByID(invalidID);

            // Assert
            Assert.True(result.IsValidationError);
        }

        [Fact]
        public async Task GetTransactionByID_WithValidID_ReturnsSuccess()
        {
            // Act
            var result = await _service.GetTransactionByID(1);

            // Assert
            Assert.True(result.IsSuccessful);
            Assert.NotNull(result.Value);
            Assert.Equal(1, result.Value.ID);
        }

        [Fact]
        public async Task GetTransactionByID_WithNonExistentID_ReturnsNotFoundError()
        {
            // Act
            var result = await _service.GetTransactionByID(999);

            // Assert
            Assert.True(result.IsNotFoundError);
            Assert.Equal("Podatci nisu pronadjeni!", result.ExceptionMessage);
        }

    }

}
