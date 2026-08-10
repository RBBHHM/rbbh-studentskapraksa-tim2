using GIT.TransactionIdempotency.API.Controllers.BaseController;
using GIT.TransactionIdempotency.BL.ServiceInterfaces;
using GIT.TransactionIdempotency.DL.DTO.Transactions;
using Microsoft.AspNetCore.Mvc;

namespace GIT.TransactionIdempotency.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController(ITransactionsService transactionsService) : BaseResuItController
    {
        private readonly ITransactionsService _transactionsService = transactionsService;

        /// <summary>
        /// Creates new dummy transaction.
        /// </summary>
        /// <param name="createTransaction">CreateTransactionDTO instance.</param>
        /// <returns>Anonymous object with response message.</returns>
        [HttpPost("CreateTransaction")]
        [ProducesResponseType(typeof(Object), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<List<GetTransactionsResponseDTO>>> CreateTransaction([FromBody] CreateTransactionDTO createTransaction)
        {
            await _transactionsService.AddTransactionToHistory(createTransaction);

            return Created(Request.Path, new { message = "Transakcija je uspjesno dodata!" });
        }

        /// <summary>
        /// Returns transactions for account.
        /// </summary>
        /// <param name="account">Partija 07.</param>
        /// <returns>List GetTransactionsResponseDTO</returns>
        [HttpGet("TransactionsPerAccount/{account}")]
        [ProducesResponseType(typeof(List<GetTransactionsResponseDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<GetTransactionsResponseDTO>>> GetTransactionsByAccount([FromRoute] string account)
        {
            var result = await _transactionsService.GetTransactionsByAccount(account);

            if (result.IsSuccessful)
            {
                return result.Value;
            }

            return HTTPExceptiontFromResult(result);
        }

        /// <summary>
        /// Returns transaction details using unique ID
        /// </summary>
        /// <param name="ID">Transaction ID.</param>
        /// <returns>GetTransactionsResponseDTO</returns>
        [HttpGet("TransactionByID{ID}")]
        [ProducesResponseType(typeof(GetTransactionsResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<GetTransactionsResponseDTO>> GetTransactionByID([FromRoute] int ID)
        {
            var result = await _transactionsService.GetTransactionByID(ID);
            return HandleResult(result);
        }
    }
}
