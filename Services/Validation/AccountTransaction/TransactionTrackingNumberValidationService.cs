using System.Text.RegularExpressions;

namespace IntraBank.Services.Validation.AccountTransaction
{

    public class TransactionTrackingNumberValidationService
    {
        private const int MinimumTrackingNumberLength = 8;
        private const int MaximumTrackingNumberLength = 255;

        public bool ValidateTrackingNumber(string incomingTrackingNumber)
        {
            if (String.IsNullOrWhiteSpace(incomingTrackingNumber))
            {
                return false;
            }

            string trimmedTrackingNumber = incomingTrackingNumber.Trim();

            bool trackingNumberLengthIsValid =
                trimmedTrackingNumber.Length >= MinimumTrackingNumberLength &&
                trimmedTrackingNumber.Length <= MaximumTrackingNumberLength;

            if (trackingNumberLengthIsValid == false)
            {
                return false;
            }

            return Regex.IsMatch(
                trimmedTrackingNumber,
                "^[A-Z0-9]+(?:-[A-Z0-9]+)+$");
        }

    }

}
