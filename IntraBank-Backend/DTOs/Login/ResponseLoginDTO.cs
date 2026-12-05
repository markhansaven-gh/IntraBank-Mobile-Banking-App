namespace IntraBank.DTOs.Login
{
    
    public class ResponseLoginDTO
    {
        
        public string AccessToken { get; set; } = String.Empty;

        public string TokenType { get; set; } = "Bearer";

        public DateTime ExpiresAtUtc { get; set; }

        public Guid UserAccountID { get; set; }

        public Guid CustomerItBelongsToID { get; set; }

        public string UserAccountLoginName { get; set; } = String.Empty;

    }

}