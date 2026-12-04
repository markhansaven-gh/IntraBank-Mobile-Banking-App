using IntraBank.Models;
using Microsoft.AspNetCore.Identity;

namespace IntraBank.Services.Hashing
{
    

    public class PasswordHashingService
    {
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

    }


}
