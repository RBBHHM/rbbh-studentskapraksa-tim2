using GIT.TransactionIdempotency.DL.Models;
using GIT.TransactionIdempotency.Exceptions.Validations;

namespace GIT.TransactionIdempotency.BL.ServiceInterfaces
{
    public interface ITodoService
    {
        /// <summary>
        /// Retrieves todo by id from JsonPlaceholder API
        /// </summary>
        /// <param name="id">id</param>
        /// <returns>Todo</returns>
        Task<Result<Todo>> GetTodoById(int id);
    }
}
