namespace IntraBank.DTOs.CRUD.AccountTransaction
{
    
    public class AccountTransactionDTOs_Create
    {
        
        public decimal Amount { get; set; }

        public string Description { get; set; } = String.Empty;

        public string TrackingNumber { get; set; } = String.Empty;

    }

}
