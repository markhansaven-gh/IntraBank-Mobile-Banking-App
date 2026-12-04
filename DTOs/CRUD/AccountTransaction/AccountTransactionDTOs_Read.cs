namespace IntraBank.DTOs.CRUD.AccountTransaction
{
    public class AccountTransactionDTOs_Read
    {
        public Guid AccountTransactionID { get; set; }

        public Guid BankAccountItBelongsToID { get; set; }

        public decimal Amount { get; set; }

        public DateTime TimeItHappened { get; set; }

        public string Description { get; set; } = String.Empty;

        public string TrackingNumber { get; set; } = String.Empty;
    }
}
