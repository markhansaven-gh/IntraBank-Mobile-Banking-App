namespace IntraBank.Services.Validation.UserAccount
{
    
    public class PasswordValidationService
    {
        private const int MinimumPasswordLength = 8;
        private const int MaximumPasswordLength = 128;
        
        public bool PasswordIsValid(string incomingPasswordStr)
        {
            if (String.IsNullOrWhiteSpace(incomingPasswordStr))
            {
                return false;
            }

            if (incomingPasswordStr.Length < MinimumPasswordLength ||
                incomingPasswordStr.Length > MaximumPasswordLength)
            {
                return false;
            }

            bool containsUppercaseLetter = incomingPasswordStr.Any((character) =>
            {
                return Char.IsUpper(character);
            });

            bool containsLowercaseLetter = incomingPasswordStr.Any((character) =>
            {
                return Char.IsLower(character);
            });

            bool containsNumber = incomingPasswordStr.Any((character) =>
            {
                return Char.IsDigit(character);
            });

            bool containsSpecialCharacter = incomingPasswordStr.Any((character) =>
            {
                return Char.IsPunctuation(character) ||
                    Char.IsSymbol(character);
            });

            return containsUppercaseLetter &&
                containsLowercaseLetter &&
                containsNumber &&
                containsSpecialCharacter;

        }

    }

}
