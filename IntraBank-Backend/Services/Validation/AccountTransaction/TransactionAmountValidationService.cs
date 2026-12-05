namespace IntraBank.Services.Validation.AccountTransaction
{

    public class TransactionAmountValidationService
    {
        private const decimal MaximumTransactionAmount =
            9999999999999999.99m;

        public bool ValidateAmount(decimal incomingAmount)
        {
            if (incomingAmount == 0)
            {
                return false;
            }

            if (incomingAmount > MaximumTransactionAmount ||
                incomingAmount < -MaximumTransactionAmount)
            {
                return false;
            }

            bool amountHasNoMoreThanTwoDecimalPlaces =
                Decimal.Round(incomingAmount, 2) == incomingAmount;

            return amountHasNoMoreThanTwoDecimalPlaces;
        }

    }

}
