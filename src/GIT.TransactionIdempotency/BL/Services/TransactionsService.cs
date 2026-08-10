using GIT.TransactionIdempotency.BL.ServiceInterfaces;
using GIT.TransactionIdempotency.DL.DTO.Transactions;
using GIT.TransactionIdempotency.DL.Entities.TranIdempotency;
using GIT.TransactionIdempotency.DL.Entities.TranIdempotency.DB;
using GIT.TransactionIdempotency.Exceptions.Validations;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace GIT.TransactionIdempotency.BL.Services
{
    public class TransactionsService(tranIdempotencyContext dbContext) : ITransactionsService
    {
        private readonly tranIdempotencyContext _dbContext = dbContext;

        /// <inheritdoc/>
        public async Task AddTransactionToHistory(CreateTransactionDTO requestBody)
        {
            var dummyTransaction = requestBody.Adapt<DummyTransaction>();

            _dbContext.DummyTransactions.Add(dummyTransaction);
            await _dbContext.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public async Task<Result<GetTransactionsResponseDTO>> GetTransactionByID(int ID)
        {
            if (ID < 1)
            {
                return Result<GetTransactionsResponseDTO>.ValidationError("ID nije validan!");
            }

            var transaction = await _dbContext.DummyTransactions.FindAsync(ID);

            if (transaction is null)
            {
                return Result<GetTransactionsResponseDTO>.NotFoundError("Podatci nisu pronadjeni!");
            }

            var response = transaction.Adapt<GetTransactionsResponseDTO>();
            return Result<GetTransactionsResponseDTO>.Success(response);
        }

        /// <inheritdoc/>
        public async Task<Result<List<GetTransactionsResponseDTO>>> GetTransactionsByAccount(string account)
        {
            if (string.IsNullOrWhiteSpace(account))
            {
                return Result<List<GetTransactionsResponseDTO>>.NotFoundError("Racun nije validan!");
            }

            var response = await _dbContext
                .DummyTransactions
                .Where(x => x.Account == account)
                .ProjectToType<GetTransactionsResponseDTO>()
                .ToListAsync();

            if (response is null || !response.Any())
            {
                return Result<List<GetTransactionsResponseDTO>>.NotFoundError("Podatci nisu pronadjeni!");
            }

            return Result<List<GetTransactionsResponseDTO>>.Success(response);
        }
    }
}