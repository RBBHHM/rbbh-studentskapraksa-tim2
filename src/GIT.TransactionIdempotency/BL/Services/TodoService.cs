using GIT.TransactionIdempotency.BL.ServiceInterfaces;
using GIT.TransactionIdempotency.DL.Models;
using GIT.TransactionIdempotency.Exceptions.Validations;

namespace GIT.TransactionIdempotency.BL.Services
{
    public class TodoService(IHttpClientFactory _httpClientFactory, ILogger<TodoService> _logger) : ITodoService
    {
        public async Task<Result<Todo>> GetTodoById(int id)
        {
            var httpClient = _httpClientFactory.CreateClient("JsonPlaceholder");
            var response = await httpClient.GetAsync($"/todos/{id}");

            if (!response.IsSuccessStatusCode)
            {
                return Result<Todo>.NotFoundError($"Todo with ID: {id} was not found!");
            }

            var todo = await response.Content.ReadAsAsync<Todo>();

            return Result<Todo>.Success(todo);
        }

    }
}
