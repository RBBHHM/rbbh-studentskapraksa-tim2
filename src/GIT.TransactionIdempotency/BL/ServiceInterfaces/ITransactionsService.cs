using GIT.TransactionIdempotency.DL.DTO.Transactions;
using GIT.TransactionIdempotency.Exceptions.Validations;

namespace GIT.TransactionIdempotency.BL.ServiceInterfaces
{
    public interface ITransactionsService
    {
        /// <summary>
        /// Create new transactions in table dbo.DummyTransactions
        /// </summary>
        /// <param name="requestBody">Request Body</param>
        public Task AddTransactionToHistory(CreateTransactionDTO requestBody);

        /// <summary>
        /// GET unique transaction by it's primary key
        /// </summary>
        /// <param name="ID">Transaction Id.</param>
        /// <returns>GetTransactionsResponseDTO</returns>
        public Task<Result<GetTransactionsResponseDTO>> GetTransactionByID(int ID);

        /// <summary>
        /// Returns a collection of transactions related to one account.
        /// </summary>
        /// <param name="account">Partija 07.</param>
        /// <returns>List GetTransactionsResponseDTO</returns>
        public Task<Result<List<GetTransactionsResponseDTO>>> GetTransactionsByAccount(string account);
    }
}
