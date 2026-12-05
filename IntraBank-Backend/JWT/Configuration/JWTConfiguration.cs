namespace IntraBank.JWT.Configuration
{
    
    public class JWTConfiguration
    {
        
        public const string SectionName = "Jwt";

        public string Issuer { get; set; } = String.Empty;
        public string Audience { get; set; } = String.Empty;
        public string SecretKey { get; set; } = String.Empty;
        public int ExpirationMinutes { get; set; }

    }

}