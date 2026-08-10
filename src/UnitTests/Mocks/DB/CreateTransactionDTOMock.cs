using GIT.TransactionIdempotency.DL.DTO.Transactions;

namespace UnitTests.Mocks.DB
{
    internal class CreateTransactionDTOMock
    {
        internal static CreateTransactionDTO Create(int ID, string account, string transactionID, string paymentType)
        {
            return new CreateTransactionDTO
            {
                Partija = account,
                BrDokum = transactionID,
                T24BrDokum = $"FT-{transactionID}",
                VrstaTransakcije = paymentType,
                Iznos = 1,
                Opis = "Payment"
            };
        }
    }
}
