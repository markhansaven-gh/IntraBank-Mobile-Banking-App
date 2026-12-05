using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace IntraBank.Hashing
{
    public static class Hashing
    {
        private static readonly IPasswordHasher<object> PasswordHasher =
            new PasswordHasher<object>(
                Options.Create(new PasswordHasherOptions()));

        public static string HashPasswordString(string inputPasswordString)
        {
            return PasswordHasher.HashPassword(
                new object(),
                inputPasswordString);
        }
    }
}
