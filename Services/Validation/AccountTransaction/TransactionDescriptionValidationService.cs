namespace IntraBank.Services.Validation.AccountTransaction
{

    public class TransactionDescriptionValidationService
    {
        private const int MinimumDescriptionLength = 3;
        private const int MaximumDescriptionLength = 1020;

        public bool ValidateTransactionDescription(string incomingDescription)
        {
            if (String.IsNullOrWhiteSpace(incomingDescription))
            {
                return false;
            }

            string trimmedDescription = incomingDescription.Trim();

            return trimmedDescription.Length >= MinimumDescriptionLength &&
                trimmedDescription.Length <= MaximumDescriptionLength;
        }

    }

}
