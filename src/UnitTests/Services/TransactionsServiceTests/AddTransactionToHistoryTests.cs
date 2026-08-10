using GIT.TransactionIdempotency.BL.ServiceInterfaces;
using GIT.TransactionIdempotency.BL.Services;
using GIT.TransactionIdempotency.DL.Entities.TranIdempotency.DB;
using Microsoft.EntityFrameworkCore;
using UnitTests.Mocks.DB;

namespace UnitTests.Services.TransactionsServiceTests
{
    public class AddTransactionToHistoryTests : IClassFixture<DummyTransactionFixture>
    {
        private readonly ITransactionsService _service;
        private readonly tranIdempotencyContext _dbContext;

        public AddTransactionToHistoryTests(DummyTransactionFixture fixture)
        {
            // load mocked data before each test
            _service = new TransactionsService(fixture._dbContext);
            _dbContext = fixture._dbContext;
        }


        [Fact]
        public async Task AddTransactionToHistory_AddsTransactionToDb()
        {
            // Arrange
            var newTransaction = CreateTransactionDTOMock.Create(100, "0799", "K1214", "110");
            var originalCount = await _dbContext.DummyTransactions.CountAsync();

            // Act
            await _service.AddTransactionToHistory(newTransaction);

            // Assert
            var newCount = await _dbContext.DummyTransactions.CountAsync();
            Assert.True(newCount > originalCount);

        }

    }
}
