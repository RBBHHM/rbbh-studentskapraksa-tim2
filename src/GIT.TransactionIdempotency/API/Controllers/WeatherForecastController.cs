using GIT.TransactionIdempotency.API.Controllers.BaseController;
using GIT.TransactionIdempotency.BL.ServiceInterfaces;
using GIT.TransactionIdempotency.DL.Models;
using Microsoft.AspNetCore.Mvc;

namespace GIT.TransactionIdempotency.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherForecastController(
        IWeatherForecastService weatherForecastService
    ) : BaseResuItController
    {
        private readonly IWeatherForecastService _weatherForecastService = weatherForecastService;

        [HttpGet()]
        [ProducesResponseType(typeof(IEnumerable<WeatherForecast>), StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<WeatherForecast>> GetWeatherForecast()
        {
            var response = _weatherForecastService.GetRandomWeatherForecast();
            return Ok(response);
        }

        [HttpGet("weatherResultExplicit/{forecast}")]
        public ActionResult<WeatherForecast> GetWeatherResultWithExplicitErrorHandling([FromRoute] string forecast)
        {
            var result = _weatherForecastService.GetRandomWeatherForecast(forecast);

            if (result.IsSuccessful)
            {
                return Ok(result.Value);
            }

            if (result.IsValidationError)
            {
                return BadRequestFromResult(result);
            }

            if (result.IsNotFoundError)
            {
                return NotFoundFromResult(result);
            }

            return InternalServerFromResult(result);
        }

        [HttpGet("weatherResult/{forecast}")]
        public ActionResult<WeatherForecast> GetWeatherResult([FromRoute] string forecast)
        {
            var result = _weatherForecastService.GetRandomWeatherForecast(forecast);

            return result.IsSuccessful ?
                Ok(result.Value) :
                HTTPExceptiontFromResult(result); // 400, 404, or 500 exception
        }

        [HttpGet("weatherResultWithHandler/{forecast}")]
        public ActionResult<WeatherForecast> weatherResultWithHandler([FromRoute] string forecast)
        {
            var result = _weatherForecastService.GetRandomWeatherForecast(forecast);
            return HandleResult(result); // any status code
        }
    }
}
