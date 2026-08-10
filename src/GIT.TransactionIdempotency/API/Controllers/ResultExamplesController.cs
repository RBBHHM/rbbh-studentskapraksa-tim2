using GIT.TransactionIdempotency.API.Controllers.BaseController;
using GIT.TransactionIdempotency.BL.ServiceInterfaces;
using GIT.TransactionIdempotency.DL.Models;
using Microsoft.AspNetCore.Mvc;

namespace GIT.TransactionIdempotency.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResultExamplesController(IResultExamplesService service) : BaseResuItController
    {
        private readonly IResultExamplesService _service = service;

        [HttpGet("ExplicitExceptions/{number}")]
        public ActionResult<string> ExplicitExceptions([FromRoute] int number)
        {
            var result = _service.ExplicitExceptions(number);
            return HandleResult(result);
        }

        [HttpGet("ExplicitSummaryValidations/{summary}")]
        public ActionResult<string> ExplicitSummaryValidations([FromRoute] string summary)
        {
            var result = _service.ExplicitSummaryValidations(summary);
            return HandleResult(result);
        }

        [HttpGet("ExplicitValidations/{temperature}")]
        public ActionResult<WeatherForecast> ExplicitValidations([FromRoute] int temperature)
        {
            var result = _service.ExplicitValidations(temperature);
            return HandleResult(result);
        }

        [HttpGet("ImplicitExceptions/{number}")]
        public ActionResult<string> ImplicitExceptions([FromRoute] int number)
        {
            var result = _service.ImplicitExceptions(number);
            return HandleResult(result);
        }

        [HttpGet("ImplicitSummaryValidations/{summary}")]
        public ActionResult<string> ImplicitSummaryValidations([FromRoute] string summary)
        {
            var result = _service.ImplicitSummaryValidations(summary);
            return HandleResult(result);
        }

        [HttpGet("ImplicitValidations/{temperature}")]
        public ActionResult<WeatherForecast> ImplicitValidations([FromQuery] int temperature)
        {
            var result = _service.ImplicitValidations(temperature);
            return HandleResult(result);
        }

        [HttpGet("GetSummaryOrError/{index}")]
        public ActionResult<string> GetSummaryOrError([FromRoute] int index)
        {
            var result = _service.GetSummaryOrError(index);
            return HandleResult(result);
        }
    }
}
