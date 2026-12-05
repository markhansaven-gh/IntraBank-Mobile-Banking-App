using System.ComponentModel.DataAnnotations;

namespace IntraBank.Models
{

    public class UserAccount { 

        [Key]
        public Guid UserAccountID { get; set; }

        public Guid CustomerItBelongsToID { get; set; }

        [Required]
        [MinLength(3)]
        [MaxLength(255)]
        // Allows letters, numbers, periods, underscores, and hyphens only.
        [RegularExpression(
            @"^[A-Za-z0-9._-]+$",
            ErrorMessage = "The login name contains invalid characters.")]
        public string UserAccountLoginName { get; set; } = String.Empty;

        [Required]
        [MaxLength(510)]
        public string PasswordHash { get; set; } = string.Empty;

    }

}
