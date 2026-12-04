namespace IntraBank.DTOs.Login
{
    
    public class RequestLoginDTO
    {
        
        public string UserName              { get; set; } = String.Empty;
        public string PasswordNotHashedStr  { get; set; } = String.Empty;

    }

}