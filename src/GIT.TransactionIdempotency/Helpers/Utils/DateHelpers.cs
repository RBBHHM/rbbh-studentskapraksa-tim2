using GIT.TransactionIdempotency.Helpers.Constants;

namespace GIT.TransactionIdempotency.Helpers.Utils
{
    public class DateHelpers
    {
        public static string ToBADateFormat(DateTime? transactionDate)
        {
            if (transactionDate is null)
            {
                throw new ArgumentOutOfRangeException(nameof(transactionDate), "Invalid transactionDate provided!");
            }

            return transactionDate?.ToString(AppConstants.BA_DATE_FORMAT);
        }
    }
}
