using GIT.TransactionIdempotency.DL.Entities.TranIdempotency.DB;
using Microsoft.EntityFrameworkCore;

namespace UnitTests.Mocks.DB
{
    public class DummyTransactionFixture
    {
        public readonly tranIdempotencyContext _dbContext;
        public DummyTransactionFixture()
        {
            // Set unique DB per test file
            var testDB = Guid.NewGuid().ToString();

            // Create mocked DB
            var options = new DbContextOptionsBuilder<tranIdempotencyContext>()
                .UseInMemoryDatabase(testDB)
                .Options;
            _dbContext = new tranIdempotencyContext(options);

            // Clear data
            _dbContext.DummyTransactions.RemoveRange(_dbContext.DummyTransactions);

            // Seed table data
            _dbContext.DummyTransactions.Add(DummyTransactionMock.CreateTransaction(1, "071", "2134", "124"));
            _dbContext.DummyTransactions.Add(DummyTransactionMock.CreateTransaction(2, "072", "2132", "110"));

            _dbContext.SaveChanges();
        }
    }
}
