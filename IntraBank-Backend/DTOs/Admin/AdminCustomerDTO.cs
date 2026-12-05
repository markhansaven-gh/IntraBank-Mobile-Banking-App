namespace IntraBank.DTOs.Admin
{
    public class AdminCustomerDTO
    {
        public Guid CustomerID { get; set; }

        public string CustomerName { get; set; } = String.Empty;

        public DateTime CustomerTimeCreated { get; set; }

        public Guid? UserAccountID { get; set; }

        public string? UserAccountLoginName { get; set; }
    }
}
