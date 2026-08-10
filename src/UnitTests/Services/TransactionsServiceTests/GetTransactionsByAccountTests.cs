using GIT.TransactionIdempotency.BL.ServiceInterfaces;
using GIT.TransactionIdempotency.BL.Services;
using UnitTests.Mocks.DB;

namespace UnitTests.Services.TransactionsServiceTests
{
    public class GetTransactionsByAccountTests : IClassFixture<DummyTransactionFixture>
    {
        private readonly ITransactionsService _service;

        public GetTransactionsByAccountTests(DummyTransactionFixture fixture)
        {
            // load mocked data before each test
            _service = new TransactionsService(fixture._dbContext);
        }

        [Fact]
        public async Task GetTransactionsByAccount_WithValidAccount_ReturnsTransactions()
        {
            // Arrange
            var result = await _service.GetTransactionsByAccount("071");

            // Assert
            Assert.True(result.IsSuccessful);
            Assert.NotNull(result.Value);
            Assert.Single(result.Value);
        }

        [Fact]
        public async Task GetTransactionsByAccount_WithInvalidAccount_ReturnsNotFoundError()
        {
            // Arrange
            var result = await _service.GetTransactionsByAccount(string.Empty);

            // Assert
            Assert.True(result.IsNotFoundError);
            Assert.Equal("Racun nije validan!", result.ExceptionMessage);
        }

        [Fact]
        public async Task GetTransactionsByAccount_WithNonExistentAccount_ReturnsNotFoundError()
        {
            // Arrange
            var result = await _service.GetTransactionsByAccount("999");

            // Assert
            Assert.True(result.IsNotFoundError);
            Assert.Equal("Podatci nisu pronadjeni!", result.ExceptionMessage);
        }
    }
}
