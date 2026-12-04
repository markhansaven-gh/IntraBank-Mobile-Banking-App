using IntraBank.Models;
using Microsoft.AspNetCore.Identity;

namespace IntraBank.Services.Hashing
{
    
    public class PasswordHashingService
    {


        // Dependency inject Asp Net Core's built in 
            // password hashing service so we can write
            // the method to hash the password. 
        private readonly IPasswordHasher<UserAccount> _passwordHasher;

        public PasswordHashingService(
            IPasswordHasher<UserAccount> passwordHasher)
        {
            _passwordHasher = passwordHasher;
        }
        
        // Validation of the password happens before this service hashes, 
            // so we can assume that the password is here validated:
        public string HashPassword(string incomingNonHashedPasswordStr)
        {
            if (String.IsNullOrWhiteSpace(incomingNonHashedPasswordStr))
            {
                throw new ArgumentException(
                    "A password is required before it can be hashed.",
                    nameof(incomingNonHashedPasswordStr));
            }

            UserAccount userAccountForHashing = new UserAccount();

            return _passwordHasher.HashPassword(
                userAccountForHashing,
                incomingNonHashedPasswordStr);
        }

        // Password verification requires we 
        public bool VerifyPassword(UserAccount userAccount,
            string incomingNonHashedPasswordStr)
        {
            
            if (String.IsNullOrWhiteSpace(incomingNonHashedPasswordStr))
            {
                return false;
            }

           // This uses ASP.NET Core's PasswordHasher<UserAccount>, 
           // registered in
            // Program.cs as the implementation of 
            // IPasswordHasher<UserAccount>:
            PasswordVerificationResult passwordVerificationResult =
                _passwordHasher.VerifyHashedPassword(
                    userAccount,
                    userAccount.PasswordHash,
                    incomingNonHashedPasswordStr
                    );

            return passwordVerificationResult != 
                    PasswordVerificationResult.Failed;

        }

    }


}
