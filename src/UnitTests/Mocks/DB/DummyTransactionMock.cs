using GIT.TransactionIdempotency.DL.Entities.TranIdempotency;

namespace UnitTests.Mocks.DB
{
    internal class DummyTransactionMock
    {
        internal static DummyTransaction CreateTransaction(int ID, string account, string transactionID, string paymentType)
        {
            return new DummyTransaction
            {
                ID = ID,
                Account = account,
                ProbisTransactionID = transactionID,
                FundsTransferID = $"FT-{transactionID}",
                TransactionDate = DateTime.Now,
                PaymentType = paymentType,
                Amount = 1,
                Description = "Payment"
            };
        }

    }
}
