using System.ComponentModel.DataAnnotations;

namespace IntraBank.DTOs.CreateUserAccount
{
    public class UserAccountCreationDTO
    {
        [Required]
        [MaxLength(255)]
        public string CustomerName { get; set; } = String.Empty;

        [Required]
        [MinLength(3)]
        [MaxLength(255)]
        [RegularExpression(
            @"^[A-Za-z0-9._-]+$",
            ErrorMessage = "The login name contains invalid characters.")]
        public string UserAccountLoginName { get; set; } = String.Empty;

        [Required]
        [MaxLength(128)]
        public string PasswordStringNotHashed { get; set; } = String.Empty;
    }
}
