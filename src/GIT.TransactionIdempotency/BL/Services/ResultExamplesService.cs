using GIT.TransactionIdempotency.BL.ServiceInterfaces;
using GIT.TransactionIdempotency.DL.Models;
using GIT.TransactionIdempotency.Exceptions.Custom;
using GIT.TransactionIdempotency.Exceptions.Validations;

namespace GIT.TransactionIdempotency.BL.Services
{
    public class ResultExamplesService : IResultExamplesService
    {
        private static readonly string[] _summaries =
        [
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        ];

        #region Explicit (Original) Result validations


        public Result<WeatherForecast> ExplicitValidations(int temperature)
        {
            if (temperature < -10000)
            {
                return Result<WeatherForecast>.ValidationError("Temperature is too small!");
            }

            if (temperature > 10000)
            {
                return Result<WeatherForecast>.ValidationError("Temperature is too great!");
            }

            var res = new WeatherForecast
            {
                TemperatureC = temperature,
                Date = DateOnly.MinValue,
                Summary = _summaries[0]
            };

            return Result<WeatherForecast>.Success(res);
        }

        public Result<string> ExplicitSummaryValidations(string summary)
        {
            if (string.IsNullOrWhiteSpace(summary))
            {
                return Result<string>.ValidationError("Invalid summary used!");
            }

            if (!_summaries.Contains(summary))
            {
                return Result<string>.NotFoundError("Missing summary!");
            }

            return Result<string>.Success(summary);
        }

        public Result<string> ExplicitExceptions(int number)
        {
            try
            {
                var isEven = number % 2 == 0;

                if (isEven)
                {
                    return Result<string>.InternalServerError("Even exception test!");
                }

                throw new Exception("Test exception!");

            }
            catch (Exception ex)
            {
                return Result<string>.InternalServerError(ex.Message);
            }
        }

        #endregion

        #region Implicit Result validations
        public Result<WeatherForecast> ImplicitValidations(int temperature)
        {
            if (temperature < -10000)
            {
                return new ValidationError("Temperature is too small!");
            }

            if (temperature > 10000)
            {
                return new ValidationError("Temperature is too great!");
            }

            var res = new WeatherForecast
            {
                TemperatureC = temperature,
                Date = DateOnly.MinValue,
                Summary = _summaries[0]
            };

            return res;
        }

        public Result<string> ImplicitSummaryValidations(string summary)
        {
            if (string.IsNullOrWhiteSpace(summary))
            {
                return new ValidationError("Invalid summary used!");
            }

            if (!_summaries.Contains(summary))
            {
                return new NotFoundError("Missing summary!");
            }

            return summary;
        }

        public Result<string> ImplicitExceptions(int number)
        {
            try
            {
                var isEven = number % 2 == 0;

                if (isEven)
                {
                    return new InternalServerError("Even exception test!");
                }

                throw new Exception("Test exception!");

            }
            catch (Exception ex)
            {
                return ex;
            }
        }

        #endregion

        #region Cast error types

        public Result<string> GetSummaryOrError(int index)
        {
            var summariesResult = GetSummaries(index);

            // Cast Exception Result string[] to Result string
            if (!summariesResult.IsSuccessful)
            {
                // Preserves ExceptionType and ExceptionMessage
                return summariesResult.CastToError<string>();
            }

            // Alternative for code above would require manual casting for each error type:

            //if (!summariesResult.IsSuccessful)
            //{
            //    if (summariesResult.IsValidationError)
            //    {
            //        return new ValidationError(summariesResult.ExceptionMessage);
            //    }
            //    else if (summariesResult.IsNotFoundError)
            //    {
            //        return new NotFoundError(summariesResult.ExceptionMessage);
            //    }
            //    else
            //    {
            //        return new InternalServerError(summariesResult.ExceptionMessage);
            //    }
            //}

            return summariesResult.Value[index];
        }

        private static Result<string[]> GetSummaries(int index)
        {
            if (index < 0)
            {
                return new ValidationError("Validation exception test!");
            }
            if (index > _summaries.Length - 1)
            {
                return new NotFoundError("NotFoundError exception test!");
            }

            return _summaries;
        }

        #endregion
    }
}
