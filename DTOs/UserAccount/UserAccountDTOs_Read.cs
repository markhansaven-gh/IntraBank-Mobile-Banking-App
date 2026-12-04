namespace IntraBank.DTOs.UserAccount
{
    public class UserAccountDTOs_Read
    {
        public Guid UserAccountID { get; set; }

        public Guid CustomerItBelongsToID { get; set; }

        public string UserAccountLoginName { get; set; } = String.Empty;
    }
}
