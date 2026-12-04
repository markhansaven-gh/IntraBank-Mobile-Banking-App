namespace IntraBank.DTOs.CRUD.UserAccount
{
    public class UserAccountDTOs_Read
    {
        public Guid UserAccountID { get; set; }

        public Guid CustomerItBelongsToID { get; set; }

        public string UserAccountLoginName { get; set; } = String.Empty;
    }
}
