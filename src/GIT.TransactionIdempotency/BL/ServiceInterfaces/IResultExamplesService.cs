using GIT.TransactionIdempotency.DL.Models;
using GIT.TransactionIdempotency.Exceptions.Validations;

namespace GIT.TransactionIdempotency.BL.ServiceInterfaces
{
    public interface IResultExamplesService
    {
        Result<string> ExplicitExceptions(int number);
        Result<string> ExplicitSummaryValidations(string summary);
        Result<WeatherForecast> ExplicitValidations(int temperature);
        Result<string> GetSummaryOrError(int index);
        Result<string> ImplicitExceptions(int number);
        Result<string> ImplicitSummaryValidations(string summary);
        Result<WeatherForecast> ImplicitValidations(int temperature);
    }
}
